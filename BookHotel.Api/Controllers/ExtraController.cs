using Microsoft.AspNetCore.Mvc;

namespace BookHotelApi.Controllers
{
    [ApiController]
    [Route("/extra")]
    public class ExtraController : ControllerBase
    {
        // private readonly IConfiguration _configuration;

        public ExtraController(IConfiguration configuration)
        {
            // _configuration = configuration;
        }

        [HttpGet]
        public IActionResult GetExtras()
        {
            var sentence = "Get Extras";
            return Ok(sentence);
        }

        [HttpPost]
        public IActionResult AddExtra()
        {
            var sentence = "Add Extra";
            return Ok(sentence);
        }

        [HttpPut]
        public IActionResult UpdateExtras()
        {
            var sentence = "Update Extras";
            return Ok(sentence);
        }

        [HttpDelete("extra_id")]
        public IActionResult DeleteExtra(int extra_id)
        {
            var sentence = $"Delete Extra {extra_id}";
            return Ok(sentence);
        }
    }
}