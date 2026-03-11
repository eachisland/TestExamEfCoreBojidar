using Microsoft.AspNetCore.Mvc;

namespace PrimeVideo.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MoviesController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok();
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            if (id == 0)
            {
             return NotFound("");   
            }

            return Ok($"{id}");
        }

        [HttpPost]
        public IActionResult Create()
        {
            return StatusCode(201, "created");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (id == 0)
            {
                return NotFound("");
            }
            
            return Ok($"{id} deleted");
        }
    }
}