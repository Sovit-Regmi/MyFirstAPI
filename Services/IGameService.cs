using System;
using MyFirstApi.Dtos;
using MyFirstApi.Models;


namespace MyFirstApi.Services;

  public interface IGameService
    {
        GameDto GetGameById(int Id);
        List<GameDto> GetGames();

        GameDto CreateGame(CreateGameDto game, string ownerId);

        GameDto UpdateGame(int Id, UpdateGameDto game);

        GameDto PatchGame(int Id, PatchGameDto game);


    }
