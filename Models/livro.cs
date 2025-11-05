using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Biblioteca.Models
{
    public class Livro
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O título é obrigatório")]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "O autor é obrigatório")]
        public string Autor { get; set; }

        [Display(Name = "Ano de Publicação")]
        public int AnoPublicacao { get; set; }

        [Range(0, int.MaxValue)]
        public int Estoque { get; set; }

        [Display(Name = "Categoria")]
        public int CategoriaId { get; set; }

        [ForeignKey("CategoriaId")]
        public Categoria? Categoria { get; set; }
    }
}