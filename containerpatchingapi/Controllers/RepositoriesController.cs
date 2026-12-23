using clustercontainerpatchingapi.Models;
using Microsoft.AspNetCore.Mvc;

namespace clustercontainerpatchingapi.Controllers
{
    [ApiController]
    [Route("api/registries/{registryName}/[controller]")]
    public class RepositoriesController : ControllerBase
    {
        [HttpGet]
        public ActionResult<List<Repository>> List(string registryName)
        {
            return Ok();
        }

        [HttpGet("{name}")]
        public ActionResult<Repository> Get(string registryName, string name)
        {
            return Ok(new Repository { Name = name });
        }
    }
}
