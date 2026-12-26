using EduHub.Application.Clubs;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using Moq;

namespace EduHub.Tests.Clubs;

public class CreateClubCommandTests
{
    [Fact]
    public async Task CreateClub_WithValidName_ReturnsCreatedClub()
    {
        var mockRepo = new Mock<IClubRepository>();
        var handler = new CreateClubCommandHandler(mockRepo.Object);
        var command = new CreateClubCommand("Tech Club", "Câu lạc bộ công nghệ");

        var result = await handler.HandleAsync(command);

        Assert.NotNull(result);
        Assert.Equal("Tech Club", result.Name);
        mockRepo.Verify(r => r.AddAsync(It.IsAny<Club>(), default), Times.Once);
    }

    [Fact]
    public async Task CreateClub_WithEmptyName_ThrowsException()
    {
        var mockRepo = new Mock<IClubRepository>();
        var handler = new CreateClubCommandHandler(mockRepo.Object);
        var command = new CreateClubCommand("", "Description");

        await Assert.ThrowsAsync<ArgumentException>(() => handler.HandleAsync(command));
        mockRepo.Verify(r => r.AddAsync(It.IsAny<Club>(), default), Times.Never);
    }

    [Fact]
    public async Task CreateClub_WithNameLongerThan50Chars_ThrowsException()
    {
        var mockRepo = new Mock<IClubRepository>();
        var handler = new CreateClubCommandHandler(mockRepo.Object);
        var command = new CreateClubCommand(new string('A', 51), "Description");

        await Assert.ThrowsAsync<ArgumentException>(() => handler.HandleAsync(command));
    }
}

public class GetClubsQueryTests
{
    [Fact]
    public async Task GetClubs_WhenEmpty_ReturnsEmptyList()
    {
        var mockRepo = new Mock<IClubRepository>();
        mockRepo.Setup(r => r.GetAllAsync(default))
                .ReturnsAsync(Enumerable.Empty<Club>());
        var handler = new GetClubsQueryHandler(mockRepo.Object);

        var result = await handler.HandleAsync(new GetClubsQuery());

        Assert.NotNull(result);
        Assert.Empty(result);
    }
}

public class GetClubByIdQueryTests
{
    [Fact]
    public async Task GetClubById_WhenIdExists_ReturnsCorrectClub()
    {
        var club = Club.Create("Tech Club", "Câu lạc bộ công nghệ");
        var mockRepo = new Mock<IClubRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(club.Id, default)).ReturnsAsync(club);
        var handler = new GetClubByIdQueryHandler(mockRepo.Object);

        var result = await handler.HandleAsync(new GetClubByIdQuery(club.Id));

        Assert.NotNull(result);
        Assert.Equal(club.Id, result!.Id);
        Assert.Equal("Tech Club", result.Name);
    }
}
