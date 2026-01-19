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

        [HttpPost]
        public void AdicionaFilme([FromBody] Filme filme)
        {
            
            filmes.Add(filme);
            Console.WriteLine(filme.Titulo);
            Console.WriteLine(filme.Duracao);
        }
    }
}
