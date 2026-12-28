using ELOR.Razzle.Services.Infrastructure;

namespace ELOR.Razzle.Middlewares
{
    // Checks the access token that passed in header or as "accessToken" parameter
    // If access token is valid, populates the scoped UserSession with an open database context

    public sealed class AuthMiddleware
    {
        private readonly RequestDelegate _next;

        public AuthMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context, AccessTokenProvider tokens, UsersRegistry users,
            DatabaseManager database, SessionManager sessions, CurrentSession curSession)
        {
            var token = ExtractToken(context);
            if (!string.IsNullOrEmpty(token))
            {
                var session = sessions.Get(token);
                if (session != null)
                {
                    users.TryGetUsername(session.UserId, out string username);
                    var db = database.Open(session.DbFile, session.Dek);
                    curSession.Set(username, session, db);
                }
            }

            await _next(context);
        }

        private static string ExtractToken(HttpContext context)
        {
            var authorization = context.Request.Headers.Authorization.ToString();
            if (!string.IsNullOrEmpty(authorization))
            {
                const string bearer = "Bearer ";
                return authorization.StartsWith(bearer, StringComparison.OrdinalIgnoreCase)
                    ? authorization[bearer.Length..].Trim()
                    : authorization.Trim();
            }

            if (context.Request.Query.TryGetValue("accessToken", out var fromQuery) && !string.IsNullOrEmpty(fromQuery))
            {
                return fromQuery;
            }

            if (context.Request.HasFormContentType &&
                context.Request.Form.TryGetValue("accessToken", out var fromForm) && !string.IsNullOrEmpty(fromForm))
            {
                return fromForm;
            }

            return null;
        }
    }
}
