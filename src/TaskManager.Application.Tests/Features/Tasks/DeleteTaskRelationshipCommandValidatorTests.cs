namespace TaskManager.Application.Tests.Features.Tasks;

using FluentValidation.TestHelper;

using TaskManager.Application.Features.Tasks;

public class DeleteTaskRelationshipCommandValidatorTests
{
    private readonly DeleteTaskRelationshipCommandValidator validator = new();

    [Fact]
    public void DeleteTaskRelationshipCommandValidator_ValidCommand_PassesValidation()
    {
        var command = new DeleteTaskRelationshipCommand
        {
            TaskId = Guid.NewGuid(),
            RelatedToId = Guid.NewGuid()
        };
        var result = this.validator.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void DeleteTaskRelationshipCommandValidator_EmptyTaskId_FailsValidation()
    {
        var command = new DeleteTaskRelationshipCommand
        {
            TaskId = Guid.Empty,
            RelatedToId = Guid.NewGuid()
        };
        var result = this.validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.TaskId);
    }

    [Fact]
    public void DeleteTaskRelationshipCommandValidator_EmptyRelatedToId_FailsValidation()
    {
        var command = new DeleteTaskRelationshipCommand
        {
            TaskId = Guid.NewGuid(),
            RelatedToId = Guid.Empty
        };
        var result = this.validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.RelatedToId);
    }
}
