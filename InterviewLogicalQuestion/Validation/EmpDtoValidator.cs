using FluentValidation;
using InterviewLogicalQuestion.DTOs.RequestDto;

namespace InterviewLogicalQuestion.Validation
{
    public class EmpDtoValidator : AbstractValidator<userReqDto>
    {
        public EmpDtoValidator()
        {
            RuleFor(x => x.FirstName)
         .NotEmpty().WithMessage("Name is required")
         .MinimumLength(3).WithMessage("Minimum 3 characters required");
            RuleFor(x => x.LastName)
               .NotEmpty().WithMessage("Name is required")
               .MinimumLength(3);

            RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .Matches(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$")
            .WithMessage("Invalid email format");
            RuleFor(x => x.Mobile)
                .NotEmpty()
                .WithMessage("Invalid email");




        }
    }
}
