using System;
using MyFirstApi.Dtos;
using MyFirstApi.Models;


namespace MyFirstApi.Services;

  public interface IGameService
    {
        Task<GameResponseDto> GetGameByIdAsync(Guid Id, CancellationToken cancellationToken);
        Task<List<GameResponseDto>> GetGamesAsync(CancellationToken cancellationToken);

        Task<GameResponseDto> CreateGameAsync(CreateGameDto game, string ownerId, CancellationToken cancellationToken);

        Task<GameResponseDto> UpdateGameAsync(Guid Id, UpdateGameDto game, CancellationToken cancellationToken);

        Task<GameResponseDto> PatchGameAsync(Guid Id, PatchGameDto game, CancellationToken cancellationToken);

        Task DeleteGameAsync(Guid Id, bool isAdmin, string userId, CancellationToken cancellationToken);


    }
