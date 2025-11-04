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
                return NotFound();

            return Ok(extras);
        }

        [HttpGet("{extra_id}")]
        public IActionResult GetExtraById(int extra_id)
        {
            var extra = _extraService.GetExtraById(extra_id);
            if (extra == null)
                return NotFound();

            return Ok(extra);
        }

        [HttpPost]
        public IActionResult AddExtra([FromBody] ExtraCreateDto extraAdd)
        {
            var extra = ExtraMapper.ToExtraEntity(extraAdd);
            _extraService.AddExtra(extra);

            var sentence = $"Add Extra. Id : {extra.ExtraId}";
            return Ok(sentence);
        }

        [HttpPut("{extra_id}")]
        public IActionResult UpdateExtra(int extra_id, [FromBody] ExtraUpdateDto extraUpdate)
        {
            _extraService.UpdateExtra(extra_id, extraUpdate);

            var sentence = $"Update Extra : {extra_id}";
            return Ok(sentence);
        }

        [HttpDelete("{extra_id}")]
        public IActionResult DeleteExtra(int extra_id)
        {
            _extraService.DeleteExtra(extra_id);

            var sentence = $"Delete Extra : {extra_id}";
            return Ok(sentence);
        }
    }
}