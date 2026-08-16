using Microsoft.Extensions.Options;
using Moq;
using RequestApproval.Application.Contracts.Auth;
using RequestApproval.Application.Contracts.Repositories;
using RequestApproval.Application.Contracts.Services;
using RequestApproval.Application.Dtos.Configs;
using RequestApproval.Application.Dtos.Request;
using RequestApproval.Application.Services;
using RequestApproval.Domain.Enums;

namespace test.Services;

[TestFixture]
public class RequestServiceTests
{
    private Mock<IRepository<Request>> _repository = null!;
    private Mock<IUnitOfWork> _unitOfWork = null!;
    private Mock<ICurrentUserService> _currentUser = null!;

    private RequestApprovalOptions _options = null!;
    private IRequestService _service = null!;

    private readonly Guid _userId =
        Guid.Parse("d5e59d47-629f-4a2c-ae91-57355bfa4e66");

    [SetUp]
    public void SetUp()
    {
        _repository = new Mock<IRepository<Request>>();
        _unitOfWork = new Mock<IUnitOfWork>();
        _currentUser = new Mock<ICurrentUserService>();

        _options = new RequestApprovalOptions
        {
            ManagerApprovalThreshold = 1_000_000
        };

        _currentUser
            .Setup(x => x.UserId)
            .Returns(_userId.ToString());

        _service = new RequestService(
            _repository.Object,
            _unitOfWork.Object,
            _currentUser.Object,
            Options.Create(_options));
    }

    #region Create

    [Test]
    public async Task CreateAsync_Should_Assign_Manager_When_Amount_Is_Equal_To_Threshold()
    {
        // Arrange
        var dto = new CreateRequestDto("Manager Request", 1_000_000, "Test");
        

        Request? createdRequest = null;

        _repository
            .Setup(x => x.AddAsync(
                It.IsAny<Request>(),
                It.IsAny<CancellationToken>()))
            .Callback<Request, CancellationToken>((request, _) =>
            {
                createdRequest = request;
                request.Id = 10;
            })
            .Returns(Task.CompletedTask);

        _unitOfWork
            .Setup(x => x.SaveChangesAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _service.CreateAsync(
            dto,
            CancellationToken.None);

        // Assert
        Assert.That(result, Is.EqualTo(10));
        Assert.That(createdRequest, Is.Not.Null);

        Assert.That(
            createdRequest!.AssignedRole,
            Is.EqualTo(RequestAssignedRole.Manager));

        Assert.That(
            createdRequest.Title,
            Is.EqualTo(dto.Title));

        Assert.That(
            createdRequest.Amount,
            Is.EqualTo(dto.Amount));
    }

    [Test]
    public async Task CreateAsync_Should_Assign_Finance_When_Amount_Is_Greater_Than_Threshold()
    {
        // Arrange
        var dto = new CreateRequestDto("Finance Request", 1_000_001, "Test");


        Request? createdRequest = null;

        _repository
            .Setup(x => x.AddAsync(
                It.IsAny<Request>(),
                It.IsAny<CancellationToken>()))
            .Callback<Request, CancellationToken>((request, _) =>
            {
                createdRequest = request;
                request.Id = 20;
            })
            .Returns(Task.CompletedTask);

        _unitOfWork
            .Setup(x => x.SaveChangesAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _service.CreateAsync(
            dto,
            CancellationToken.None);

        // Assert
        Assert.That(result, Is.EqualTo(20));
        Assert.That(createdRequest, Is.Not.Null);

        Assert.That(
            createdRequest!.AssignedRole,
            Is.EqualTo(RequestAssignedRole.Finance));
    }

    [Test]
    public async Task CreateAsync_Should_Add_Request_And_Save_Changes()
    {
        // Arrange
        var dto = new CreateRequestDto("Test Request",500_000, "Test");


        _repository
            .Setup(x => x.AddAsync(
                It.IsAny<Request>(),
                It.IsAny<CancellationToken>()))
            .Callback<Request, CancellationToken>((request, _) =>
            {
                request.Id = 100;
            })
            .Returns(Task.CompletedTask);

        _unitOfWork
            .Setup(x => x.SaveChangesAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        await _service.CreateAsync(
            dto,
            CancellationToken.None);

        // Assert
        _repository.Verify(
            x => x.AddAsync(
                It.Is<Request>(r =>
                    r.Title == dto.Title &&
                    r.Amount == dto.Amount &&
                    r.Description == dto.Description),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _unitOfWork.Verify(
            x => x.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    #endregion

    #region Get

    [Test]
    public async Task GetAsync_Should_Return_User_Own_Requests()
    {
        // Arrange
        var request = Request.Create(
            "My Request",
            500_000,
            "Test",
            RequestAssignedRole.Manager);

        request.Id = 1;
        request.CreatedBy = _userId.ToString();

        _repository
            .Setup(x => x.FindAsync(
                It.IsAny<System.Linq.Expressions.Expression<Func<Request, bool>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([request]);

        _currentUser
            .Setup(x => x.IsInRole("Manager"))
            .Returns(false);

        _currentUser
            .Setup(x => x.IsInRole("Finance"))
            .Returns(false);

        // Act
        var result = await _service.GetAsync(
            CancellationToken.None);

        // Assert
        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].Id, Is.EqualTo(1));
        Assert.That(result[0].Title, Is.EqualTo("My Request"));
    }

    [Test]
    public async Task GetAsync_Should_Return_Manager_Assigned_Requests_When_User_Is_Manager()
    {
        // Arrange
        var request = Request.Create(
            "Manager Request",
            500_000,
            "Test",
            RequestAssignedRole.Manager);

        request.Id = 2;

        _currentUser
            .Setup(x => x.IsInRole("Manager"))
            .Returns(true);

        _currentUser
            .Setup(x => x.IsInRole("Finance"))
            .Returns(false);

        _repository
            .Setup(x => x.FindAsync(
                It.IsAny<System.Linq.Expressions.Expression<Func<Request, bool>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([request]);

        // Act
        var result = await _service.GetAsync(
            CancellationToken.None);

        // Assert
        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(
            result[0].AssignedRole,
            Is.EqualTo(RequestAssignedRole.Manager));
    }

    #endregion

    #region Approve

    [Test]
    public async Task ApproveAsync_Should_Approve_Request_When_User_Has_Assigned_Role()
    {
        // Arrange
        var request = Request.Create(
            "Manager Request",
            500_000,
            "Test",
            RequestAssignedRole.Manager);

        request.Id = 1;

        _repository
            .Setup(x => x.GetByIdAsync(
                1,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(request);

        _currentUser
            .Setup(x => x.IsInRole("Manager"))
            .Returns(true);

        _unitOfWork
            .Setup(x => x.SaveChangesAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        await _service.ApproveAsync(
            1,
            CancellationToken.None);

        // Assert
        Assert.That(
            request.Status,
            Is.EqualTo(RequestStatus.Approved));

        _repository.Verify(
            x => x.Update(request),
            Times.Once);

        _unitOfWork.Verify(
            x => x.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task ApproveAsync_Should_Throw_Unauthorized_When_User_Does_Not_Have_Assigned_Role()
    {
        // Arrange
        var request = Request.Create(
            "Manager Request",
            500_000,
            "Test",
            RequestAssignedRole.Manager);

        request.Id = 1;

        _repository
            .Setup(x => x.GetByIdAsync(
                1,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(request);

        _currentUser
            .Setup(x => x.IsInRole("Manager"))
            .Returns(false);

        // Act & Assert
        var exception = Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () =>
                await _service.ApproveAsync(
                    1,
                    CancellationToken.None));

        Assert.That(
            exception!.Message,
            Is.EqualTo(
                "You are not allowed to approve or reject this request."));

        _unitOfWork.Verify(
            x => x.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    #endregion

    #region Reject

    [Test]
    public async Task RejectAsync_Should_Reject_Request_When_User_Has_Assigned_Role()
    {
        // Arrange
        var request = Request.Create(
            "Finance Request",
            5_000_000,
            "Test",
            RequestAssignedRole.Finance);

        request.Id = 2;

        _repository
            .Setup(x => x.GetByIdAsync(
                2,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(request);

        _currentUser
            .Setup(x => x.IsInRole("Finance"))
            .Returns(true);

        _unitOfWork
            .Setup(x => x.SaveChangesAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        await _service.RejectAsync(
            2,
            CancellationToken.None);

        // Assert
        Assert.That(
            request.Status,
            Is.EqualTo(RequestStatus.Rejected));

        _repository.Verify(
            x => x.Update(request),
            Times.Once);

        _unitOfWork.Verify(
            x => x.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task RejectAsync_Should_Throw_KeyNotFound_When_Request_Does_Not_Exist()
    {
        // Arrange
        _repository
            .Setup(x => x.GetByIdAsync(
                999,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Request?)null);

        // Act & Assert
        var exception = Assert.ThrowsAsync<KeyNotFoundException>(
            async () =>
                await _service.RejectAsync(
                    999,
                    CancellationToken.None));

        Assert.That(
            exception!.Message,
            Is.EqualTo(
                "Request with id '999' was not found."));
    }

    #endregion
}