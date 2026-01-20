using System.ComponentModel.DataAnnotations;

namespace CSharpFilmesAPI.Models
{
    public class Filme
    {
        public int Id { get; set; }

        // DataNotation = Valida entrada dos dados
        [Required(ErrorMessage = "O titulo do filme é obrigatório")]
        public string Titulo { get; set; }
        [Required]
        [MaxLength(50, ErrorMessage = "O campo Genero não pode conter mais do que 50 caracteres")]
        public string Genero{ get; set; }
        [Required]
        [Range(70, 600, ErrorMessage = "A duração do filme deve ser entre 70 e 400 minutos")]
        public int Duracao { get; set; }
    }
}
