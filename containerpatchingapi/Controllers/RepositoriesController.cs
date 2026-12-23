using clustercontainerpatchingapi.Models;
using clustercontainerpatchingapi.Storage;
using Microsoft.AspNetCore.Mvc;

namespace clustercontainerpatchingapi.Controllers
{
    [ApiController]
    [Route("apis/patching.example.com/v1/registries/{registryName}/[controller]")]
    public class RepositoriesController : ControllerBase
    {
        IStorage storage;
        public RepositoriesController(IStorage storage)
        {
            this.storage = storage;
        }
        [HttpGet]
        public ActionResult<List<Repository>> List(string registryName)
        {
            return Ok(storage.GetRepositories(registryName));
        }

        [HttpGet("{name}")]
        public ActionResult<Repository> Get(string registryName, string name)
        {
            return Ok(storage.GetRepository(registryName, name));
        }

        [HttpPut("{name}")]
        public ActionResult<Repository> Put(string registryName, string name)
        {
            return Ok(storage.CreateRepository(registryName, new Repository { Name = name }));
        }
    }
}
