using Branca;
using System.Text.Json;

namespace ELOR.Razzle.Services.Infrastructure
{
    public sealed class AccessTokenService
    {
        private readonly BrancaService _branca;
        // private readonly uint _lifetimeSeconds; // 0 = non-expiring

        public AccessTokenService(IConfiguration configuration)
        {
            var hexKey = configuration["Auth:BrancaKey"]
                         ?? throw new InvalidOperationException("Auth:BrancaKey is not configured.");

            var key = Convert.FromHexString(hexKey);
            // _lifetimeSeconds = configuration.GetValue("Auth:TokenLifetimeSeconds", (uint)0);

            var settings = new BrancaSettings
            {
                // TokenLifetimeInSeconds = _lifetimeSeconds > 0 ? _lifetimeSeconds : null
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
