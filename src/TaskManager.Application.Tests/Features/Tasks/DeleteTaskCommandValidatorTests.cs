namespace TaskManager.Application.Tests.Features.Tasks;

using FluentValidation.TestHelper;

using TaskManager.Application.Features.Tasks;

public class DeleteTaskCommandValidatorTests
{
    private readonly DeleteTaskCommendValidator validator = new();

    [Fact]
    public void DeleteTaskCommandValidator_ValidCommand_PassesValidation()
    {
        var command = new DeleteTaskCommand(Guid.NewGuid());
        var result = this.validator.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void DeleteTaskCommandValidator_EmptyId_FailsValidation()
    {
        var command = new DeleteTaskCommand(Guid.Empty);
        var result = this.validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Id);
    }
}
