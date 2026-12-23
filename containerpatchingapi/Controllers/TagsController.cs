using clustercontainerpatchingapi.Models;
using clustercontainerpatchingapi.Storage;
using Microsoft.AspNetCore.Mvc;

namespace clustercontainerpatchingapi.Controllers
{
    [ApiController]
    [Route("apis/patching.example.com/v1/registries/{registryName}/repositories/{repositoryName}/[controller]")]
    public class TagsController : ControllerBase
    {
        IStorage storage;
        public TagsController(IStorage storage)
        {
            this.storage = storage;
        }

        [HttpGet]
        public ActionResult<List<Tag>> List(string registryName, string repositoryName)
        {
            return Ok(storage.GetTags(registryName, repositoryName));
        }

        [HttpGet("{name}")]
        public ActionResult<Tag> Get(string registryName, string repositoryName, string name)
        {
            return Ok(storage.GetTag(registryName, repositoryName, name));
        }

        [HttpPost]
        public ActionResult<Tag> Post(string registryName, string repositoryName, [FromBody]Tag tag)
        {
            return Ok(storage.CreateTag(registryName, repositoryName, tag));
        }
    }
}
