using AiSprintManager.Application.Features.Auth.Commands;
using FluentAssertions;
using FluentValidation.TestHelper;

namespace AiSprintManager.UnitTests.Validators;

public class LoginCommandValidatorTests
{
    private readonly LoginCommandValidator _validator = new();

    [Fact]
    public void Should_HaveError_When_EmailIsEmpty()
    {
        var result = _validator.TestValidate(new LoginCommand("", "password"));
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void Should_HaveError_When_EmailIsInvalid()
    {
        var result = _validator.TestValidate(new LoginCommand("not-an-email", "password"));
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void Should_HaveError_When_PasswordIsEmpty()
    {
        var result = _validator.TestValidate(new LoginCommand("user@test.com", ""));
        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void Should_NotHaveErrors_When_Valid()
    {
        var result = _validator.TestValidate(new LoginCommand("user@test.com", "password123"));
        result.ShouldNotHaveAnyValidationErrors();
    }
}
