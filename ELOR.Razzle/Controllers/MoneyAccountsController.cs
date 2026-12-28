using ELOR.Razzle.Attributes;
using ELOR.Razzle.DTO.Requests;
using ELOR.Razzle.Services;

namespace ELOR.Razzle.Controllers
{
    public class MoneyAccountsController : APIControllerBase
    {
        private readonly MoneyAccountsService _service;

        public MoneyAccountsController(MoneyAccountsService service)
        {
            _service = service;
        }

        [AuthRequired]
        [Idempotent]
        public async Task<object> AddAsync(MoneyAccountAddRequest request)
        {
            return await _service.AddAsync(request);
        }

        [AuthRequired]
        public async Task<object> GetAsync(MoneyAccountsGetRequest request)
        {
            return await _service.GetAsync(request);
        }
    }
}
