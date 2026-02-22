using Microsoft.AspNetCore.Mvc;
using BookHotelApi.Models;
using BookHotelApi.DTOs;
using BookHotelApi.Services;
using Microsoft.AspNetCore.Authorization;
using BookHotelApi.Utils;
using Microsoft.IdentityModel.Tokens;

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
            if (extras.IsNullOrEmpty())
                return NotFound();

            return Ok(extras);
        }

        [Authorize(Roles = $"{Roles.Responsable},{Roles.Administrateur}")]
        [HttpPost]
        public IActionResult AddExtra([FromBody] ExtraReceiveDto extraAdd)
        {
            var extra = ExtraMapper.ToExtraEntity(extraAdd);

            var extras = _extraService.GetExtras()?.Find(e => e.ExtraName == extraAdd.ExtraName);

            if (extras != null)
                return Conflict( new { message = "Un extra avec le même nom existe déjà." }); 

            _extraService.AddExtra(extra);

            return Created(string.Empty, new { extra_id = extra.ExtraId });
        }

        [Authorize(Roles = $"{Roles.Responsable},{Roles.Administrateur}")]
        [HttpPut("{extra_id}")]
        public IActionResult UpdateExtra(int extra_id, [FromBody] ExtraReceiveDto extraUpdate)
        {
            _extraService.UpdateExtra(extra_id, extraUpdate);

            return NoContent();
        }

        [Authorize(Roles = $"{Roles.Responsable},{Roles.Administrateur}")]
        [HttpPut]
        public IActionResult UpdateExtras([FromBody] List<ExtraBatchUpdateDto> extrasUpdate)
        {
            _extraService.UpdateExtras(extrasUpdate);

            return NoContent();
        }

        [Authorize(Roles = $"{Roles.Responsable},{Roles.Administrateur}")]
        [HttpDelete("{extra_id}")]
        public IActionResult DeleteExtra(int extra_id)
        {
            _extraService.DeleteExtra(extra_id);

            return NoContent();
        }
    }
}