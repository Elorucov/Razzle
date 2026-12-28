using ELOR.Razzle.Data.Entities;
using ELOR.Razzle.DTO;
using ELOR.Razzle.DTO.Requests;
using ELOR.Razzle.Mappings;
using ELOR.Razzle.Services.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ELOR.Razzle.Services
{
    public class MoneyAccountsService
    {
        private readonly CurrentSession _session;
        private readonly RazzleMapper _mapper;

        public MoneyAccountsService(CurrentSession session, RazzleMapper mapper)
        {
            _session = session;
            _mapper = mapper;
        }

        public async Task<uint> AddAsync(MoneyAccountAddRequest request)
        {
            if (await _session.DB.MoneyAccounts.AnyAsync(t => t.Name == request.Name && t.Type == request.Type))
                throw ServiceException.AlreadyExists();

            MoneyAccount acc = new MoneyAccount
            {
                Name = request.Name,
                Type = request.Type.Value,
                InitialBalance = request.Balance,
                CurrentBalance = request.Balance
            };
            await _session.DB.MoneyAccounts.AddAsync(acc);
            await _session.DB.SaveChangesAsync();
            return acc.Id;
        }

        // TODO: filter by type
        public async Task<APIList<MoneyAccountDTO>> GetAsync(MoneyAccountsGetRequest request)
        {
            var result = await GetInternalAsync(request.Ids);
            return new APIList<MoneyAccountDTO> { Count = result.count, Items = _mapper.ToDto(result.accounts) };
        }

        public async Task<(int count, List<MoneyAccount> accounts)> GetInternalAsync(List<uint> ids)
        {
            var query = _session.DB.MoneyAccounts.AsQueryable();
            if (ids.Count > 0) query = query.Where(t => ids.Contains(t.Id));

            var count = await query.CountAsync();
            var items = await query.OrderBy(t => t.Id).ToListAsync();
            return (count, items);
        }
    }
}
