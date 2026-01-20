using CSharpFilmesAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace CSharpFilmesAPI.Controllers
{
    // Define uma class controller
    [ApiController]
    // Define a rota base para o controller (usando o nome da class)
    [Route("[controller]")]
    public class FilmeController : ControllerBase
    {

        private static List<Filme> filmes = new List<Filme>();
        private static int id = 0;

        [HttpPost]
        public void AdicionaFilme([FromBody] Filme filme)
        {

            filme.Id = id++;
            filmes.Add(filme);
            Console.WriteLine(filme.Titulo);
            Console.WriteLine(filme.Genero);
            Console.WriteLine(filme.Duracao);
        }

        [HttpGet]
        [Route("todos")]
        public IEnumerable<Filme> retornaTodosFilmes()
        {
            return filmes;
        }

        [HttpGet]
        // Get com paginação (Skipa x e retorna y)
        public IEnumerable<Filme> retornaFilmes([FromQuery] int skip, [FromQuery] int take)
        {
            return filmes.Skip(skip).Take(take);
        }

        [HttpGet("{id}")]
        //get usando linQ para filtro
        public Filme? RecuperaFilmePorID(int id)
        {
            return filmes.FirstOrDefault(filme => filme.Id == id);
        }
    }
}
