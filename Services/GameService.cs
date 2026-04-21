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
        private static GameResponseDto MapToDto(Game game)
        {
            return new GameResponseDto
            {
                Id = game.Id,
                Name = game.Name,
                ReleaseDate = game.ReleaseDate,
                CostPrice = game.CostPrice,
            };
        }

        private static Game GetGameOrThrow(Guid id)
        {
            return GameStore.Games.Find(g => g.Id == id) ?? throw new NotFoundException($"Game with Id {id} not found.", "Game", id.ToString());
        }



        public List<GameResponseDto> GetGames()
        {
            return GameStore.Games.Select(MapToDto).ToList();
            
        }

        public GameResponseDto GetGameById(Guid id)
        {
            var game = GetGameOrThrow(id);
            return MapToDto(game);
        }

        public GameResponseDto CreateGame(CreateGameDto dto, string ownerId)
        {
            _validator.ValidateCreate(dto);
            if (string.IsNullOrWhiteSpace(ownerId))
                throw new ForbiddenException("User must be authenticated to create a game.", "Authentication");

            var game = new Game
            {
                Id = Guid.NewGuid(), // generates a new unique identifier for the game.
                Name = dto.Name,
                ReleaseDate = dto.ReleaseDate,
                CostPrice = dto.CostPrice,
                OwnerId = ownerId,
                CreatedAt = DateTime.UtcNow, 
                UpdatedAt = DateTime.UtcNow
            };
            GameStore.Games.Add(game);
            return MapToDto(game);
        }
        

            

        public GameResponseDto UpdateGame(Guid id, UpdateGameDto dto)
        {
            var game = GetGameOrThrow(id);
            _validator.ValidateUpdate(dto, game);
            game.Name = dto.Name;
            game.ReleaseDate = dto.ReleaseDate;
            game.CostPrice = dto.CostPrice;

            return MapToDto(game);
        }

        public GameResponseDto PatchGame(Guid id, PatchGameDto dto)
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