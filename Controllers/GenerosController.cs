using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using PeliculasAPI.Entidades;

namespace PeliculasAPI.Controllers
{
    [Route("api/generos")]
    [ApiController]
    public class GenerosController : ControllerBase
    {
        private const string cacheTag = "generos";
        private readonly IOutputCacheStore outputCacheStore;

        public GenerosController(IOutputCacheStore outputCacheStore)
        {
            this.outputCacheStore = outputCacheStore;
        }

        [HttpGet]
        public List<Genero> Get()
        {
            return new List<Genero>
            {
                new Genero{ Id = 1, Nombre = "Drama"},
                new Genero{ Id = 2, Nombre = "Comedia"},
                new Genero{ Id = 3, Nombre = "Acción"},
            };
        }

        [HttpGet("{id:int}")]
        [OutputCache(Tags = [cacheTag])]
        public async Task<ActionResult<Genero>> Get(int id)
        {
            throw new NotImplementedException();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Genero genero)
        {
            throw new NotImplementedException();
        }

        [HttpPut]
        public void Put() 
        {
            throw new NotImplementedException();
        }

        [HttpDelete]
        public void Delete()
        {
            throw new NotImplementedException();
        }
    }
}
