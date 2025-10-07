namespace Application.Dto.SteamApi;

public class GetAppListResponse
{
    public required AppList Applist { get; init; }
}

public class AppList
{
    public required List<App> Apps { get; init; }
}

public class App
{
    public required long AppId { get; init; }
    public required string Name { get; init; }
}