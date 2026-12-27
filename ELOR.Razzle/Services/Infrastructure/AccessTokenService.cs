using Branca;
using System.Text.Json;

namespace ELOR.Razzle.Services.Infrastructure
{
    public sealed class AccessTokenService
    {
        private readonly BrancaService _branca;

        public AccessTokenService(IConfiguration configuration)
        {
            var hexKey = configuration["Auth:BrancaKey"]
                         ?? throw new InvalidOperationException("Auth:BrancaKey is not configured.");

            var key = Convert.FromHexString(hexKey);

            var settings = new BrancaSettings
            {
                TokenLifetimeInSeconds = null
            };

            _branca = new BrancaService(key, settings);
        }

        public string Create<T>(T payload)
        {
            var token = _branca.Encode(JsonSerializer.SerializeToUtf8Bytes<T>(payload));
            return token;
        }

        public T Decode<T>(string token)
        {
            if (!_branca.TryDecode(token, out var payload)) return (T)default;

            try
            {
                return JsonSerializer.Deserialize<T>(payload);
            }
            catch (JsonException)
            {
                return (T)default;
            }
        }
    }
}
