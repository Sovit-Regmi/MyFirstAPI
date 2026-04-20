using System;
using MyFirstApi.Dtos;
using MyFirstApi.Models;

namespace MyFirstApi.Services
{
  

    public class GameService : IGameService
    {
        private readonly IGameValidator _validator;

        public GameService(IGameValidator validator)
        {
            _validator = validator;
        }
        private static GameDto MapToDto(Game game)
        {
            return new GameDto
            {
                Id = game.Id,
                Name = game.Name,
                ReleaseDate = game.ReleaseDate,
                CostPrice = game.CostPrice,
                OwnerId = game.OwnerId
            };
        }

        private static Game GetGameOrThrow(int id)
        {
            return GameStore.Games.Find(g => g.Id == id) ?? throw new NotFoundException($"Game with Id {id} not found.", "Game", id.ToString());
        }



        public List<GameDto> GetGames()
        {
            return GameStore.Games.Select(MapToDto).ToList();
            
        }

        public GameDto GetGameById(int id)
        {
            var game = GetGameOrThrow(id);
            return MapToDto(game);
        }

        public GameDto CreateGame(CreateGameDto dto, string ownerId)
        {
            _validator.ValidateCreate(dto);

            var game = new Game
            {
                Id = GameStore.Games.Count + 1,
                Name = dto.Name,
                ReleaseDate = dto.ReleaseDate,
                CostPrice = dto.CostPrice,
                OwnerId = ownerId
            };
            GameStore.Games.Add(game);
            return MapToDto(game);
        }
        

            

        public GameDto UpdateGame(int id, UpdateGameDto dto)
        {
            var game = GetGameOrThrow(id);
            _validator.ValidateUpdate(dto, game);
            game.Name = dto.Name;
            game.ReleaseDate = dto.ReleaseDate;
            game.CostPrice = dto.CostPrice;

            return MapToDto(game);
        }

        public GameDto PatchGame(int id, PatchGameDto dto)
        {
            var game = GetGameOrThrow(id);
            _validator.ValidatePatch(dto, game);
            if (dto.Name != null)
            {
                game.Name = dto.Name;
            }
            if (dto.ReleaseDate != null)
            {
                game.ReleaseDate = dto.ReleaseDate.Value;
            }
            if (dto.CostPrice != null)
            {
                game.CostPrice = dto.CostPrice.Value;
            }

            return MapToDto(game);
        }

}

}