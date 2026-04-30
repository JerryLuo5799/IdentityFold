using FluentAssertions;
using IdentityFold.Domain.Entities;
using Xunit;

namespace IdentityFold.UnitTests.Domain;

public class ApprovalRequestTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateRequest()
    {
        // Arrange
        var workflowId = Guid.NewGuid();
        var requesterId = Guid.NewGuid();
        var requestType = "Permission";
        var requestData = "{\"permissionId\":\"123\"}";

        // Act
        var request = ApprovalRequest.Create(workflowId, requesterId, requestType, requestData);

        // Assert
        request.Should().NotBeNull();
        request.WorkflowId.Should().Be(workflowId);
        request.RequesterId.Should().Be(requesterId);
        request.RequestType.Should().Be(requestType);
        request.RequestData.Should().Be(requestData);
        request.Status.Should().Be("Pending");
        request.CurrentStep.Should().Be(0);
        request.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Approve_ShouldUpdateStatusAndCompletedAt()
    {
        // Arrange
        var request = ApprovalRequest.Create(Guid.NewGuid(), Guid.NewGuid(), "Permission", "{}");
        var comments = "同意";

        // Act
        request.Approve(comments);

        // Assert
        request.Status.Should().Be("Approved");
        request.Comments.Should().Be(comments);
        request.CompletedAt.Should().NotBeNull();
    }

    [Fact]
    public void Reject_ShouldUpdateStatusAndCompletedAt()
    {
        // Arrange
        var request = ApprovalRequest.Create(Guid.NewGuid(), Guid.NewGuid(), "Permission", "{}");
        var comments = "权限过大";

        // Act
        request.Reject(comments);

        // Assert
        request.Status.Should().Be("Rejected");
        request.Comments.Should().Be(comments);
        request.CompletedAt.Should().NotBeNull();
    }

    [Fact]
    public void Cancel_ShouldUpdateStatusAndCompletedAt()
    {
        // Arrange
        var request = ApprovalRequest.Create(Guid.NewGuid(), Guid.NewGuid(), "Permission", "{}");

        // Act
        request.Cancel();

        // Assert
        request.Status.Should().Be("Cancelled");
        request.CompletedAt.Should().NotBeNull();
    }

    [Fact]
    public void MoveToNextStep_ShouldIncrementStepAndSetApprover()
    {
        // Arrange
        var request = ApprovalRequest.Create(Guid.NewGuid(), Guid.NewGuid(), "Permission", "{}");
        var nextApproverId = Guid.NewGuid().ToString();

        // Act
        request.MoveToNextStep(nextApproverId);

        // Assert
        request.CurrentStep.Should().Be(1);
        request.CurrentApproverId.Should().Be(nextApproverId);
    }
}
