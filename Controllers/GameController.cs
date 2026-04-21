using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyFirstApi.Dtos;
using MyFirstApi.Models;
using MyFirstApi.Services;

namespace MyFirstApi.Controllers
{
    [Route("games")]
    [ApiController]
    public class GameController : ControllerBase
    {
        private readonly IGameService _GameService;


        public GameController(IGameService gameService)
        {
            _GameService = gameService;
        }

        

        [HttpGet]
        public IActionResult GetAllGames()
        {
            return Ok(_GameService.GetGames());
        }

        [HttpGet("{id}")]
        public IActionResult GetGameById(Guid id)
        {
          
            var game = _GameService.GetGameById(id);
          
         
            return Ok(game);
        }


        [Authorize] 

        [HttpPost]

        public IActionResult CreateGame(CreateGameDto dto)
        {
            var userId = User.Identity?.Name ?? throw new UnauthorizedException("User must be authenticated to create a game.");

            
            
            var game = _GameService.CreateGame(dto, userId);
         
            return CreatedAtAction(nameof(GetGameById), new { id = game.Id }, game);

    }

    [Authorize(Roles = "Admin")]

    [HttpDelete("{id}")]

    public IActionResult DeleteGame(Guid id)
    {

        var game = _GameService.GetGameById(id);
      
        GameStore.Games.RemoveAll(g => g.Id == id);
        return NoContent();
    }

    [HttpPut("{id}")]
    public IActionResult UpdateGame(Guid id, UpdateGameDto dto)
    {
        var game = _GameService.GetGameById(id);
      
        var updatedGame = _GameService.UpdateGame(id, dto);
        return Ok(updatedGame);
    }

    [HttpPatch("{id}")]
    public IActionResult PatchGame(Guid id, PatchGameDto dto)
    {
        var game = _GameService.GetGameById(id);
      
        var patchedGame = _GameService.PatchGame(id, dto);
        return Ok(patchedGame);
    }
}}
