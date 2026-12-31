using ELOR.Razzle.Data.Entities;
using ELOR.Razzle.Data.Enums;
using ELOR.Razzle.DTO.Requests;
using ELOR.Razzle.Extensions;
using ELOR.Razzle.Mappings;
using ELOR.Razzle.Services.Infrastructure;

namespace ELOR.Razzle.Services
{
    public sealed class CashFlowsService
    {
        private readonly CurrentSession _session;
        private readonly MoneyAccountsService _accounts;
        private readonly TasksService _tasks;
        private readonly RazzleMapper _mapper;

        public CashFlowsService(CurrentSession session, MoneyAccountsService accounts, TasksService tasks, RazzleMapper mapper)
        {
            _session = session;
            _accounts = accounts;
            _tasks = tasks;
            _mapper = mapper;
        }

        public async Task<uint> AddAsync(CashFlowAddRequest request)
        {
            // note that validator can return error if type is null
            var flow = request.Type.Value;
            bool isIncrease = flow.IsIncrease();

            List<uint> accIds = new List<uint>(2) { request.MoneyAccountId };

            if (flow == CashFlowType.TransferBetweenAccounts) accIds.Add(request.TargetMoneyAccountId);

            // Checking accounts
            var acc = await _accounts.GetInternalAsync(accIds);
            MoneyAccount sourceAcc = acc.accounts.SingleOrDefault(a => a.Id == request.MoneyAccountId);
            MoneyAccount targetAcc = null;

            if (sourceAcc == null) throw ServiceException.NoMoneyAccountFound();
            if (sourceAcc.CurrentBalance < request.Amount && !isIncrease) throw ServiceException.NotEnoughMoneyInAccount();

            if (flow == CashFlowType.TransferBetweenAccounts)
            {
                targetAcc = acc.accounts.SingleOrDefault(a => a.Id == request.TargetMoneyAccountId);
                if (targetAcc == null) throw ServiceException.NoMoneyAccountFoundForTransfer();
            }

            long updatedBalance = isIncrease
                ? sourceAcc.CurrentBalance + request.Amount
                : sourceAcc.CurrentBalance - request.Amount;

            throw new NotImplementedException();
        }
    }
}
