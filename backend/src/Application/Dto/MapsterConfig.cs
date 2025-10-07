using Application.Dto.Game;
using Application.Dto.Hub.Sessions;
using Domain.Entities;
using Domain.Entities.Hub.Sessions;
using Mapster;

namespace Application.Dto;

public static class MapsterConfig
{
    public static void Configure()
    {
        TypeAdapterConfig<GameEntity, GameDetailsDto>.NewConfig();

        TypeAdapterConfig<SessionEntity, SessionPreviewDto>.NewConfig()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest.RoomId, src => src.RoomId)
            .Map(dest => dest.Name, src => src.Name)
            .Map(dest => dest.StartDate, src => src.StartDate)
            .Map(dest => dest.EndDate, src => src.EndDate)
            .Map(dest => dest.ParticipantCount, src => src.Participants.Count);

        TypeAdapterConfig<SessionParticipantEntity, SessionParticipantDto>.NewConfig()
            .Map(dest => dest.Username, src => src.User.Username)
            .Map(
                dest => dest.ProfilePicture,
                src =>
                    src.User.FileResources.FirstOrDefault() != null 
                        ? src.User.FileResources.FirstOrDefault()!.Url 
                        : null);

        TypeAdapterConfig<SessionEntity, SessionDto>.NewConfig();
        TypeAdapterConfig<SessionFileResourceEntity, SessionFileResourceDto>.NewConfig();
    }
}