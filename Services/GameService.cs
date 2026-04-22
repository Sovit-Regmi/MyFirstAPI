using System;
using Microsoft.EntityFrameworkCore;
using MyFirstApi.Data;
using MyFirstApi.Dtos;
using MyFirstApi.Models;


namespace MyFirstApi.Services
{
  

    public class GameService : IGameService
    {
        private readonly AppDbContext _dbContext;

        public GameService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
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

        private  async Task<Game> GetGameOrThrowAsync(Guid id,CancellationToken cancellationToken)
        {
            return await _dbContext.Games.FindAsync([id], cancellationToken) ?? throw new NotFoundException($"Game with Id {id} not found.", "Game", id.ToString());
        }



        public async Task<List<GameResponseDto>> GetGamesAsync(CancellationToken cancellationToken)
        {
            var games = await _dbContext.Games.AsNoTracking().ToListAsync(cancellationToken);
            return games.Select(MapToDto).ToList();
        }

        public async Task<GameResponseDto> GetGameByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            var game = await GetGameOrThrowAsync(id, cancellationToken);
            return MapToDto(game);
        }

        public async Task<GameResponseDto> CreateGameAsync(CreateGameDto dto, string ownerId, CancellationToken cancellationToken)
        {
            var game = new Game(dto.Name, dto.ReleaseDate, dto.CostPrice, ownerId);
            await _dbContext.Games.AddAsync(game, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return MapToDto(game);
        }
        

            

        public async Task<GameResponseDto> UpdateGameAsync(Guid id, UpdateGameDto dto, CancellationToken cancellationToken)
        {
            var game = await GetGameOrThrowAsync(id, cancellationToken);
            game.UpdateName(dto.Name);
            game.UpdateReleaseDate(dto.ReleaseDate);
            game.UpdatePricing(dto.CostPrice);
            
            await _dbContext.SaveChangesAsync(cancellationToken);

            return MapToDto(game);
        }

        public async Task<GameResponseDto> PatchGameAsync(Guid id, PatchGameDto dto, CancellationToken cancellationToken)
        {
            var game = await GetGameOrThrowAsync(id, cancellationToken);
            if (dto.Name != null)
            {
                game.UpdateName(dto.Name);
            }
            if (dto.ReleaseDate.HasValue)            {
                game.UpdateReleaseDate(dto.ReleaseDate.Value);
            }
            if (dto.CostPrice.HasValue)            {
                game.UpdatePricing(dto.CostPrice.Value);
            }
            await _dbContext.SaveChangesAsync(cancellationToken);

            return MapToDto(game);
        }

        public async Task DeleteGameAsync(Guid id, bool isAdmin, string userId, CancellationToken cancellationToken)
        {
            
            var game = await GetGameOrThrowAsync(id, cancellationToken);

            
            if (!isAdmin && game.OwnerId!= userId)
            {
                throw new ForbiddenException(
            message: "Only the owner or an admin can delete this game.",
            requiredPermission: "Game_Delete_Permission",
            userId: userId
        );
            }
            _dbContext.Games.Remove(game);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

}

}