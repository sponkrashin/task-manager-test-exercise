namespace TaskManager.Application.Tests.Features.Tasks;

using FluentValidation.TestHelper;

using TaskManager.Application.Features.Tasks;

public class AddTaskRelationshipCommandValidatorTests
{
    private readonly AddTaskRelationshipCommandValidator validator = new();

    [Fact]
    public void AddTaskRelationshipCommandValidator_ValidCommand_PassesValidation()
    {
        var command = new AddTaskRelationshipCommand
        {
            TaskId = Guid.NewGuid(),
            RelatedToId = Guid.NewGuid(),
            Relationship = "parent"
        };
        var result = this.validator.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void AddTaskRelationshipCommandValidator_EmptyTaskId_FailsValidation()
    {
        var command = new AddTaskRelationshipCommand
        {
            TaskId = Guid.Empty,
            RelatedToId = Guid.NewGuid(),
            Relationship = "parent"
        };
        var result = this.validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.TaskId);
    }

    [Fact]
    public void AddTaskRelationshipCommandValidator_EmptyRelatedToId_FailsValidation()
    {
        var command = new AddTaskRelationshipCommand
        {
            TaskId = Guid.NewGuid(),
            RelatedToId = Guid.Empty,
            Relationship = "parent"
        };
        var result = this.validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.RelatedToId);
    }

    [Fact]
    public void AddTaskRelationshipCommandValidator_EmptyRelationship_FailsValidation()
    {
        var command = new AddTaskRelationshipCommand
        {
            TaskId = Guid.NewGuid(),
            RelatedToId = Guid.NewGuid(),
            Relationship = ""
        };
        var result = this.validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Relationship);
    }

    [Fact]
    public void AddTaskRelationshipCommandValidator_LongRelationship_FailsValidation()
    {
        var command = new AddTaskRelationshipCommand
        {
            TaskId = Guid.NewGuid(),
            RelatedToId = Guid.NewGuid(),
            Relationship = new string('a', 101)
        };
        var result = this.validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Relationship);
    }
}
