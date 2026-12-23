using clustercontainerpatchingapi.Models;
using Microsoft.AspNetCore.Mvc;

namespace clustercontainerpatchingapi.Controllers
{
    [ApiController]
    [Route("api/registries/{registryName}/repositories/{repositoryName}/[controller]")]
    public class ManifestsController : ControllerBase
    {
        [HttpGet]
        public ActionResult<List<Manifest>> List(string registryName, string repositoryName)
        {
            return Ok();
        }

        [HttpGet("{name}")]
        public ActionResult<Manifest> Get(string registryName, string repositoryName, string name)
        {
            return Ok(new Manifest { Name = name });
        }
    }
}
