using ELOR.Razzle.Data.Enums;
using ELOR.Razzle.DTO.Requests;
using FluentValidation;

namespace ELOR.Razzle.Validators
{
    public sealed class SignInRequestValidator : AbstractValidator<SignInRequest>
    {
        public SignInRequestValidator()
        {
            RuleFor(x => x.Username).NotEmpty();
            RuleFor(x => x.Password).NotEmpty();
        }
    }

    public sealed class SignUpRequestValidator : AbstractValidator<SignUpRequest>
    {
        public SignUpRequestValidator()
        {
            RuleFor(x => x.Username)
                .NotEmpty()
                .Length(4, 32)
                .Matches("^[A-Za-z0-9_-]+$").WithMessage("may only contain letters, digits, '_' and '-'");
            RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
        }
    }

    public sealed class TagAddRequestValidator : AbstractValidator<TagAddRequest>
    {
        public TagAddRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .Length(0, 64);
            RuleFor(x => x.Type).NotEmpty();
        }
    }

    public sealed class MoneyAccountAddRequestValidator : AbstractValidator<MoneyAccountAddRequest>
    {
        public MoneyAccountAddRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .Length(0, 64);
            RuleFor(x => x.Type).NotEmpty();
            RuleFor(x => x.Balance).GreaterThan(0);
        }
    }

    public sealed class CashFlowAddRequestValidator : AbstractValidator<CashFlowAddRequest>
    {
        // Do not forget about "cheap" currencies.
        // At the end of 2026, 10,000,000,000 IRR ~ 4920.45 USD, kek.
        private const long MaxAmount = 1_000_000_000_000; // 10 billion with 2 decimals
        private static readonly TimeSpan FutureTolerance = TimeSpan.FromMinutes(5);

        public CashFlowAddRequestValidator()
        {
            RuleFor(x => x.Type).NotEmpty();
            RuleFor(x => x.MoneyAccountId).NotEmpty();

            RuleFor(x => x.Amount)
                .GreaterThan(0)
                .LessThanOrEqualTo(MaxAmount); 

            RuleFor(x => x.OccurredAt)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .GreaterThan(0)
                .Must(ms => ms <= DateTimeOffset.UtcNow.Add(FutureTolerance).ToUnixTimeMilliseconds())
                .WithMessage("'occurredAt' must not be in the future.");

            RuleForEach(x => x.TagIds).NotEmpty();

            When(x => x.Type is CashFlowType.DebtRepaid or CashFlowType.DebtReturned, () =>
            {
                RuleFor(x => x.DebtId).NotEmpty();
            });

            When(x => x.Type is CashFlowType.LoanTaken or CashFlowType.LoanGiven, () =>
            {
                RuleFor(x => x.DebtId)
                    .Must((x, debtId) => (debtId != 0) ^ !string.IsNullOrWhiteSpace(x.DebtName))
                    .WithMessage("Specify either debtId or debtName, but not both.");

                RuleFor(x => x.DebtName).MaximumLength(64);
            });

            When(x => x.Type == CashFlowType.TransferBetweenAccounts, () =>
            {
                RuleFor(x => x.TargetMoneyAccountId)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty()
                    .NotEqual(x => x.MoneyAccountId)
                    .WithMessage("The account number is same");
            });
        }
    }

    public sealed class NoteCreateRequestValidator : AbstractValidator<NoteCreateRequest>
    {
        public NoteCreateRequestValidator()
        {
            RuleFor(x => x.Text)
                .NotEmpty()
                .Length(0, 2048);
            RuleForEach(x => x.TagIds).NotEmpty();
        }
    }

    public sealed class TaskCreateRequestValidator : AbstractValidator<TaskCreateRequest>
    {
        public TaskCreateRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .Length(0, 128);
        }
    }
}
