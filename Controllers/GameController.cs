using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyFirstApi.Dtos;
using MyFirstApi.Models;
using MyFirstApi.Services;

namespace MyFirstApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GamesController : ControllerBase
    {
        private readonly IGameService _GameService;


        public GamesController(IGameService gameService)
        {
            _GameService = gameService;
        }

        

        [HttpGet]
        public async Task<IActionResult> GetAllGames(CancellationToken cancellationToken)
        {
            return Ok(await _GameService.GetGamesAsync(cancellationToken));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetGameById(Guid id, CancellationToken cancellationToken)
        {
            var game = await _GameService.GetGameByIdAsync(id, cancellationToken);
          
         
            return Ok(game);
        }


        [Authorize] 

        [HttpPost]

        public async Task<IActionResult> CreateGame(CreateGameDto dto, CancellationToken cancellationToken)
        {
            var userId = User.Identity?.Name ?? throw new UnauthorizedAccessException("User must be authenticated to create a game.");

            
            var game = await _GameService.CreateGameAsync(dto, userId, cancellationToken);
         
            return CreatedAtAction(nameof(GetGameById), new { id = game.Id }, game);

    }

    [Authorize]
    [HttpDelete("{id}")]

    public async Task<IActionResult> DeleteGame(Guid id, CancellationToken cancellationToken)
    {
        var userId = User.Identity?.Name;
        var isAdmin = User.IsInRole("Admin");
        await _GameService.DeleteGameAsync(id, isAdmin, userId, cancellationToken);
      
        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateGame(Guid id, UpdateGameDto dto)
    {
        var cancellationToken = HttpContext.RequestAborted;
      
        var updatedGame = await _GameService.UpdateGameAsync(id, dto, cancellationToken);
        return Ok(updatedGame);
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> PatchGame(Guid id, PatchGameDto dto)
    {
        var cancellationToken = HttpContext.RequestAborted;
      
        var patchedGame = await _GameService.PatchGameAsync(id, dto, cancellationToken);
        return Ok(patchedGame);
    }
}}
