using ELOR.Razzle.Data.Enums;

namespace ELOR.Razzle.Extensions
{
    public static class EnumExtensions
    {
        public static bool IsIncrease(this CashFlowType flow)
        {
            switch (flow)
            {
                case CashFlowType.Earned:
                case CashFlowType.LoanTaken:
                case CashFlowType.DebtReturned:
                    return true;
                default:
                    return false;
            }
        }
    }
}
