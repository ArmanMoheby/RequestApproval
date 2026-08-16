using RequestApproval.Domain.Enums;

namespace test.Domain;

[TestFixture]
public class RequestTests
{
    [Test]
    public void Create_Should_Create_Pending_Request()
    {
        // Arrange & Act
        var request = Request.Create(
            "خرید لپ تاپ",
            50_000_000,
            "لپ تاپ برای واحد فنی",
            RequestAssignedRole.Finance);

        // Assert
        Assert.That(request.Title, Is.EqualTo("خرید لپ تاپ"));
        Assert.That(request.Amount, Is.EqualTo(50_000_000));
        Assert.That(
            request.Description,
            Is.EqualTo("لپ تاپ برای واحد فنی"));

        Assert.That(
            request.AssignedRole,
            Is.EqualTo(RequestAssignedRole.Finance));

        Assert.That(
            request.Status,
            Is.EqualTo(RequestStatus.Pending));
    }
    [Test]
    public void Approve_Should_Change_Status_To_Approved()
    {
        // Arrange
        var request = Request.Create(
            "Test",
            100_000,
            null,
            RequestAssignedRole.Manager);

        // Act
        request.Approve();

        // Assert
        Assert.That(
            request.Status,
            Is.EqualTo(RequestStatus.Approved));
    }

    [Test]
    public void Reject_Should_Change_Status_To_Rejected()
    {
        // Arrange
        var request = Request.Create(
            "Test",
            100_000,
            null,
            RequestAssignedRole.Manager);

        // Act
        request.Reject();

        // Assert
        Assert.That(
            request.Status,
            Is.EqualTo(RequestStatus.Rejected));
    }

    [Test]
    public void Approve_Should_Throw_When_Request_Is_Not_Pending()
    {
        // Arrange
        var request = Request.Create(
            "Test",
            100_000,
            null,
            RequestAssignedRole.Manager);

        request.Approve();

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(
            () => request.Approve());

        Assert.That(
            exception!.Message,
            Is.EqualTo(
                "Only pending requests can be approved or rejected."));
    }

    [Test]
    public void Reject_Should_Throw_When_Request_Is_Not_Pending()
    {
        // Arrange
        var request = Request.Create(
            "Test",
            100_000,
            null,
            RequestAssignedRole.Manager);

        request.Reject();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => request.Reject());
    }
}