using clustercontainerpatchingapi.Models;
using Microsoft.AspNetCore.Mvc;

namespace clustercontainerpatchingapi.Controllers
{
    [ApiController]
    [Route("api/registries/{registryName}/repositories/{repositoryName}/[controller]")]
    public class TagsController : ControllerBase
    {
        [HttpGet]
        public ActionResult<List<Tag>> List(string registryName, string repositoryName)
        {
            return Ok();
        }

        [HttpGet("{name}")]
        public ActionResult<Tag> Get(string registryName, string repositoryName, string name)
        {
            return Ok(new Tag { Name = name });
        }
    }
}
