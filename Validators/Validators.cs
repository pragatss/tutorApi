using FluentValidation;
using TutorAPI.Models.DTOs;

namespace TutorAPI.Validators
{
    public class RegisterDtoValidator : AbstractValidator<RegisterDto>
    {
        public RegisterDtoValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty()
                .WithMessage("First name is required")
                .MaximumLength(50)
                .WithMessage("First name cannot exceed 50 characters");

            RuleFor(x => x.LastName)
                .NotEmpty()
                .WithMessage("Last name is required")
                .MaximumLength(50)
                .WithMessage("Last name cannot exceed 50 characters");

            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("Email is required")
                .EmailAddress()
                .WithMessage("Invalid email format");

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage("Password is required")
                .MinimumLength(6)
                .WithMessage("Password must be at least 6 characters")
                .MaximumLength(100)
                .WithMessage("Password cannot exceed 100 characters");

            RuleFor(x => x.ConfirmPassword)
                .Equal(x => x.Password)
                .WithMessage("Password confirmation does not match");

            RuleFor(x => x.AgreeToTerms)
                .Equal(true)
                .WithMessage("You must agree to the terms and conditions");
        }
    }

    public class LoginDtoValidator : AbstractValidator<LoginDto>
    {
        public LoginDtoValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("Email is required")
                .EmailAddress()
                .WithMessage("Invalid email format");

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage("Password is required");
        }
    }

    public class CreateDocumentDtoValidator : AbstractValidator<CreateDocumentDto>
    {
        public CreateDocumentDtoValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty()
                .WithMessage("Title is required")
                .MaximumLength(255)
                .WithMessage("Title cannot exceed 255 characters");

            RuleFor(x => x.Description)
                .MaximumLength(1000)
                .WithMessage("Description cannot exceed 1000 characters");

            RuleFor(x => x.Category)
                .MaximumLength(100)
                .WithMessage("Category cannot exceed 100 characters");
        }
    }

    public class CreateFolderDtoValidator : AbstractValidator<CreateFolderDto>
    {
        public CreateFolderDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Folder name is required")
                .MaximumLength(255)
                .WithMessage("Folder name cannot exceed 255 characters");

            RuleFor(x => x.Description)
                .MaximumLength(1000)
                .WithMessage("Description cannot exceed 1000 characters");

            RuleFor(x => x.Category)
                .MaximumLength(100)
                .WithMessage("Category cannot exceed 100 characters");
        }
    }

    public class CreateCalendarEventDtoValidator : AbstractValidator<CreateCalendarEventDto>
    {
        public CreateCalendarEventDtoValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty()
                .WithMessage("Event title is required")
                .MaximumLength(255)
                .WithMessage("Event title cannot exceed 255 characters");

            RuleFor(x => x.Date)
                .NotEmpty()
                .WithMessage("Event date is required");

            RuleFor(x => x.Description)
                .MaximumLength(2000)
                .WithMessage("Description cannot exceed 2000 characters");
        }
    }

    public class AIOperationRequestDtoValidator : AbstractValidator<AIOperationRequestDto>
    {
        public AIOperationRequestDtoValidator()
        {
            RuleFor(x => x.Operation)
                .NotEmpty()
                .WithMessage("Operation is required")
                .Must(BeValidOperation)
                .WithMessage("Invalid operation. Valid operations are: generate-questions, combine-documents, create-summary, extract-key-points");

            RuleFor(x => x.DocumentIds)
                .NotEmpty()
                .WithMessage("At least one document ID is required")
                .Must(x => x.Count > 0)
                .WithMessage("At least one document ID is required");

            RuleFor(x => x.CustomPrompt)
                .MaximumLength(2000)
                .WithMessage("Custom prompt cannot exceed 2000 characters");
        }

        private static bool BeValidOperation(string operation)
        {
            var validOperations = new[] { "generate-questions", "combine-documents", "create-summary", "extract-key-points" };
            return validOperations.Contains(operation.ToLowerInvariant());
        }
    }
}
