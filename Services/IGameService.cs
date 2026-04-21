using System;
using MyFirstApi.Dtos;
using MyFirstApi.Models;


namespace MyFirstApi.Services;

  public interface IGameService
    {
        GameResponseDto GetGameById(Guid Id);
        List<GameResponseDto> GetGames();

        GameResponseDto CreateGame(CreateGameDto game, string ownerId);

        GameResponseDto UpdateGame(Guid Id, UpdateGameDto game);

        GameResponseDto PatchGame(Guid Id, PatchGameDto game);


    }
