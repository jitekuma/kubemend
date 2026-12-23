using clustercontainerpatchingapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace clustercontainerpatchingapi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegistriesController : ControllerBase
    {
        [HttpGet]
        public IActionResult List()
        {
            return Ok();
        }

        [HttpGet("{name}")]
        public ActionResult<Registry> Get(string name)
        {           
            return Ok(new Registry { Name = name });
        }
    }
}
