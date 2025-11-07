using Microsoft.AspNetCore.Mvc;
using BookHotelApi.Models;
using BookHotelApi.DTOs;
using BookHotelApi.Services;

namespace BookHotelApi.Controllers
{
    [ApiController]
    [Route("/extra")]
    public class ExtraController : ControllerBase
    {
        private readonly ExtraService _extraService;

        public ExtraController(ExtraService extraService)
        {
            _extraService = extraService;
        }

        [HttpGet]
        public IActionResult GetExtras()
        {
            var extras = _extraService.GetExtras();
            if (extras == null)
                return NoContent();

            return Ok(extras);
        }

        [HttpPost]
        public IActionResult AddExtra([FromBody] ExtraCreateDto extraAdd)
        {
            // GESTION TOKEN TEMPORAIRE ---
            var userIdHeader = Request.Headers["UserId"].ToString();
            if (string.IsNullOrEmpty(userIdHeader))
                return BadRequest(new { message = "ID utilisateur manquant dans le header." });

            if (!int.TryParse(userIdHeader, out int userId))
                return BadRequest(new { message = "ID utilisateur invalide." });

            // --------------------------------

            var extra = ExtraMapper.ToExtraEntity(extraAdd);

            var extras = _extraService.GetExtras()?.Find(e => e.ExtraName == extraAdd.ExtraName);

            if (extras != null)
                return Conflict( new { message = "Un extra avec le même nom existe déjà." }); 

            _extraService.AddExtra(extra);

            return Created();
        }

        [HttpPut("{extra_id}")]
        public IActionResult UpdateExtra(int extra_id, [FromBody] ExtraUpdateDto extraUpdate)
        {
            // GESTION TOKEN TEMPORAIRE ---
            var userIdHeader = Request.Headers["UserId"].ToString();
            if (string.IsNullOrEmpty(userIdHeader))
                return BadRequest(new { message = "ID utilisateur manquant dans le header." });

            if (!int.TryParse(userIdHeader, out int userId))
                return BadRequest(new { message = "ID utilisateur invalide." });

            // --------------------------------

            _extraService.UpdateExtra(extra_id, extraUpdate);

            return NoContent();
        }

        [HttpDelete("{extra_id}")]
        public IActionResult DeleteExtra(int extra_id)
        {
            // GESTION TOKEN TEMPORAIRE ---
            var userIdHeader = Request.Headers["UserId"].ToString();
            if (string.IsNullOrEmpty(userIdHeader))
                return BadRequest(new { message = "ID utilisateur manquant dans le header." });

            if (!int.TryParse(userIdHeader, out int userId))
                return BadRequest(new { message = "ID utilisateur invalide." });

            // --------------------------------

            _extraService.DeleteExtra(extra_id);

            return Ok();
        }
    }
}