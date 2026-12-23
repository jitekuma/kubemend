using clustercontainerpatchingapi.Models;
using clustercontainerpatchingapi.Storage;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace clustercontainerpatchingapi.Controllers
{
    [ApiController]
    [Route("apis/patching.example.com/v1/[controller]")]
    public class RegistriesController : ControllerBase
    {

        IStorage storage;
        public RegistriesController(IStorage storage)
        {
            this.storage = storage;
        }

        [HttpGet]
        public IActionResult List()
        {
            return Ok(storage.GetRegistries());
        }

        [HttpGet("{name}")]
        public ActionResult<Registry> Get(string name)
        {           
            return Ok(storage.GetRegistry(name));
        }

        [HttpPost]
        public ActionResult<Registry> Put([FromBody] Registry registry)
        {
            return Ok(storage.CreateRegistry(registry));
        }
    }
}
