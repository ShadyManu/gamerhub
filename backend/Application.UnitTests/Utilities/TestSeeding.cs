using Domain.Entities;

namespace Application.UnitTests.Utilities;

public static class TestSeeding
{
    public static readonly Guid UserId = Guid.NewGuid();
    public const string Username = "Test Username";
    
    public static readonly Guid FirstGameId = Guid.NewGuid();
    private static readonly Guid SecondGameId = Guid.NewGuid();
    
    public static readonly List<GameEntity> GameEntitiesSeed =
    [
        new()
        {
            Id = FirstGameId,
            AppId = 1,
            Name = "Test Game 1",
            SmallDescription = "Small Description 1",
            Description = "Description 1",
            ImageUrl = "http://example.com/image1.jpg",
            OfficialWebsite = "http://example.com",
            Developers = "Dev 1",
            Publishers = "Publisher 1",
            ReleaseDate = "2023-01-01",
            IsComingSoon = false
        },
        new()
        {
            Id = SecondGameId,
            AppId = 2,
            Name = "Test Game 2",
            SmallDescription = "Small Description 2",
            Description = "Description 2",
            ImageUrl = "http://example.com/image2.jpg",
            Developers = "Dev 2",
            Publishers = "Publisher 2"
        },
    ];
}