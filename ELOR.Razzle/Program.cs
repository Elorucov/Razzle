using ELOR.Razzle.API;
using ELOR.Razzle.Controllers;
using ELOR.Razzle.Mappings;
using ELOR.Razzle.Middlewares;
using ELOR.Razzle.ModelBinders;
using ELOR.Razzle.Services;
using ELOR.Razzle.Services.Infrastructure;
using FluentValidation;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ELOR.Razzle
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            SQLitePCL.Batteries_V2.Init();

            // Directory where encrypted DB files are stored within users registry
            var dataDir = Path.Combine(AppContext.BaseDirectory, "data");
            Directory.CreateDirectory(dataDir);

            var builder = WebApplication.CreateBuilder(args);

            builder.Services
                .AddControllers(options =>
                {
                    options.ModelBinderProviders.Insert(0, new EnumModelBinderProvider());
                    options.ModelBinderProviders.Insert(0, new CommaSeparatedCollectionModelBinderProvider());
                    options.Conventions.Add(new VKAPIStyleRouteConvention());
                    options.Filters.Add<ValidationFilter>();
                    options.Filters.Add<APIResultFilter>();
                })
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                    options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
                });

            if (builder.Environment.IsDevelopment())
            {
                builder.Services.AddCors(options =>
                {
                    options.AddDefaultPolicy(
                        policy =>
                        {
                            policy.AllowAnyHeader();
                            policy.AllowAnyMethod();
                            policy.AllowAnyOrigin();
                        });
                });
            }

            // FluentValidation property names are reported in camelCase
            // PropertyNameResolver changes requestParams -> key
            ValidatorOptions.Global.PropertyNameResolver = (_, member, _) =>
                member is null ? null : char.ToLowerInvariant(member.Name[0]) + member.Name[1..];

            // DisplayNameResolver changes prop name in requestParams -> value to the same as PropertyNameResolver
            ValidatorOptions.Global.DisplayNameResolver = (_, member, _) =>
                member is null ? null : char.ToLowerInvariant(member.Name[0]) + member.Name[1..];

            builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly, includeInternalTypes: true);

            builder.Services.AddSingleton(new UsersRegistry(dataDir));
            builder.Services.AddSingleton(new DatabaseManager(dataDir));
            builder.Services.AddSingleton<SessionManager>();
            builder.Services.AddSingleton<AccessTokenProvider>();
            builder.Services.AddSingleton<RazzleMapper>();

            builder.Services.AddMemoryCache();
            builder.Services.AddSingleton<IdempotencyStore>();

            builder.Services.AddSingleton<AuthService>();
            builder.Services.AddScoped<CurrentSession>();
            builder.Services.AddScoped<TagsService>();
            builder.Services.AddScoped<TasksService>();
            builder.Services.AddScoped<CashFlowsService>();
            builder.Services.AddScoped<MoneyAccountsService>();
            builder.Services.AddScoped<NotesService>();

            var app = builder.Build();

            app.UseMiddleware<APIExceptionMiddleware>();
            app.UseRouting();
            if (app.Environment.IsDevelopment()) app.UseCors();
            app.UseMiddleware<AuthMiddleware>();

            app.MapControllers();

            app.MapFallback("/{**path}", (HttpContext context) =>
                APIResults.WriteError(context,
                    new ApiError { Code = ErrorCodes.UnknownMethod, Message = "Unknown method passed" },
                    StatusCodes.Status404NotFound, context.RequestAborted));

            app.Services.GetService<SessionManager>().LoadActiveSessionsAsync().Wait();

            app.Run();
        }
    }
}
