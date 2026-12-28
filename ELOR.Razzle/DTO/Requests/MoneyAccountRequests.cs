using ELOR.Razzle.Data.Enums;

namespace ELOR.Razzle.DTO.Requests
{
    public class MoneyAccountAddRequest : IIdempotentRequest
    {
        public string Name { get; set; }
        public MoneyAccountType? Type { get; set; } // nullable is required, otherwise the "NotEmpty" validator and "EnumModelBinder" won't work correctly together!
        public long Balance { get; set; }

        public int RandomId { get; set; }
    }

    public class MoneyAccountsGetRequest
    {
        public List<uint> Ids { get; set; } = new List<uint>();
    }
}
