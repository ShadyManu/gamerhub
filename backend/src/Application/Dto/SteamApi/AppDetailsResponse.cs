namespace Application.Dto.SteamApi;

using System.Collections.Generic;

public class AppDetailsResponse
{
    public bool Success { get; set; }
    public GameData Data { get; set; }

    public AppDetailsResponse(bool success, GameData data)
    {
        Success = success;
        Data = data;
    }

    public class GameData
    {
        public string Type { get; set; }
        public string Name { get; set; }
        public int SteamAppId { get; set; }
        public int RequiredAge { get; set; }
        public bool IsFree { get; set; }
        public List<int> Dlc { get; set; }
        public string DetailedDescription { get; set; }
        public string AboutTheGame { get; set; }
        public string ShortDescription { get; set; }
        public string SupportedLanguages { get; set; }
        public string HeaderImage { get; set; }
        public string CapsuleImage { get; set; }
        public string CapsuleImageV5 { get; set; }
        public string Website { get; set; }
        public PcRequirements PcRequirements { get; set; }
        public MacRequirements MacRequirements { get; set; }
        public LinuxRequirements LinuxRequirements { get; set; }
        public List<string> Developers { get; set; }
        public List<string> Publishers { get; set; }
        public List<int> Packages { get; set; }
        public List<PackageGroup> PackageGroups { get; set; }
        public Platforms Platforms { get; set; }
        public List<Category> Categories { get; set; }
        public List<Genre> Genres { get; set; }
        public List<Screenshot> Screenshots { get; set; }

        public GameData(string type, string name, int steamAppId, int requiredAge, bool isFree, List<int> dlc,
            string detailedDescription, string aboutTheGame, string shortDescription, string supportedLanguages, 
            string headerImage, string capsuleImage, string capsuleImageV5, string website, PcRequirements pcRequirements,
            MacRequirements macRequirements, LinuxRequirements linuxRequirements, List<string> developers, 
            List<string> publishers, List<int> packages, List<PackageGroup> packageGroups, Platforms platforms,
            List<Category> categories, List<Genre> genres, List<Screenshot> screenshots)
        {
            Type = type;
            Name = name;
            SteamAppId = steamAppId;
            RequiredAge = requiredAge;
            IsFree = isFree;
            Dlc = dlc;
            DetailedDescription = detailedDescription;
            AboutTheGame = aboutTheGame;
            ShortDescription = shortDescription;
            SupportedLanguages = supportedLanguages;
            HeaderImage = headerImage;
            CapsuleImage = capsuleImage;
            CapsuleImageV5 = capsuleImageV5;
            Website = website;
            PcRequirements = pcRequirements;
            MacRequirements = macRequirements;
            LinuxRequirements = linuxRequirements;
            Developers = developers;
            Publishers = publishers;
            Packages = packages;
            PackageGroups = packageGroups;
            Platforms = platforms;
            Categories = categories;
            Genres = genres;
            Screenshots = screenshots;
        }
    }

    public class PcRequirements
    {
        public string Minimum { get; set; }
    }

    public class MacRequirements
    {
        public string Minimum { get; set; }
    }

    public class LinuxRequirements
    {
        public string Minimum { get; set; }
    }

    public class PackageGroup
    {
        public string Name { get; set; }
        public string Title { get; set; }
        public string SelectionText { get; set; }
        public bool IsRecurringSubscription { get; set; }
        public List<PackageOption> Subs { get; set; }
    }

    public class PackageOption
    {
        public int PackageId { get; set; }
        public string OptionText { get; set; }
        public bool IsFreeLicense { get; set; }
        public int PriceInCentsWithDiscount { get; set; }
    }

    public class Platforms
    {
        public bool Windows { get; set; }
        public bool Mac { get; set; }
        public bool Linux { get; set; }
    }

    public class Category
    {
        public int Id { get; set; }
        public string Description { get; set; }
    }

    public class Genre
    {
        public string Id { get; set; }
        public string Description { get; set; }
    }

    public class Screenshot
    {
        public int Id { get; set; }
        public string PathThumbnail { get; set; }
        public string PathFull { get; set; }
    }
}
