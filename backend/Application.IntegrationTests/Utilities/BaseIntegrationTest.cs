using Domain.Entities;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace Application.IntegrationTests.Utilities;

public abstract class BaseIntegrationTest : BaseIntegrationTestSeed, IClassFixture<IntegrationTestWebAppFactory>
{
    protected readonly HttpClient HttpClient;

    protected BaseIntegrationTest(IntegrationTestWebAppFactory factory)
    {
        var scope = factory.Services.CreateScope();
        
        HttpClient = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
    }
}

public abstract class BaseIntegrationTestSeed
{
    protected static readonly Guid FirstGameId = Guid.NewGuid();
    private static readonly Guid SecondGameId = Guid.NewGuid();
    
    protected readonly List<GameEntity> GameEntitiesSeed =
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