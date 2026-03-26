using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;

namespace LazyGamesApi.Controllers.V1
{
    [ApiVersion("1.0")]
    [ApiController]
    public class GamesController : BaseApiController
    {
        [HttpGet]
        public IActionResult GetGames()
        {
            var games = new[]
            {
                new { Id = 1, Name = "Chess" },
                new { Id = 2, Name = "TicTacToe" }
            };

            return Ok(games);
        }

        [HttpGet("{id}")]
        public IActionResult GetGameById(int id)
        {
            var game = new { Id = id, Name = "Sample Game" };

            return Ok(game);
        }

        [HttpPost]
        public IActionResult CreateGame([FromBody] object game)
        {
            return Ok(new
            {
                Message = "Game created",
                Data = game
            });
        }
    }
}