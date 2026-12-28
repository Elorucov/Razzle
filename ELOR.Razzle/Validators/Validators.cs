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

    public sealed class NoteCreateRequestValidator : AbstractValidator<NoteCreateRequest>
    {
        public NoteCreateRequestValidator()
        {
            RuleFor(x => x.Text)
                .NotEmpty()
                .Length(0, 2048);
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
