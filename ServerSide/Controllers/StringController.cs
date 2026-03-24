using Microsoft.AspNetCore.Mvc;
using StringRatioCalculatorLib;

namespace ServerSide.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class StringController : ControllerBase
    {
        private readonly StringClass _libraryObject;

        public StringController(StringClass libraryObject)
        {
            _libraryObject = libraryObject;
        }

        [HttpGet(Name = "ProcessString")]
        public IActionResult ProcessString(string value)
        {
            var res = _libraryObject.ProcessString(value);

            if (string.IsNullOrEmpty(res))
            {
                return StatusCode(500);
            }

            return Ok(res);
        }
    }
}