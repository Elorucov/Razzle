using ELOR.Razzle.Attributes;
using ELOR.Razzle.DTO.Requests;
using ELOR.Razzle.Services;

namespace ELOR.Razzle.Controllers
{
    public class CashFlowsController : APIControllerBase
    {
        private readonly CashFlowsService _service;

        public CashFlowsController(CashFlowsService service)
        {
            _service = service;
        }

        [AuthRequired]
        [Idempotent]
        public async Task<object> AddAsync(CashFlowAddRequest request)
        {
            return await _service.AddAsync(request);
        }
    }
}
