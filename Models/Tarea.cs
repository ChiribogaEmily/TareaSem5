using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmilyAyuda.Models
{
    public class Tarea
    {
        [Key]
        public int TareaId { get; set; }

        [Required(ErrorMessage = "El título es requerido")]
        [StringLength(200)]
        [Display(Name = "Título")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción es requerida")]
        [StringLength(1000)]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de Entrega")]
        public DateTime FechaEntrega { get; set; }

        [Required]
        [Range(0, 100)]
        [Display(Name = "Puntos")]
        public int Puntos { get; set; }

        [Required]
        [Display(Name = "Publicada")]
        public bool Publicada { get; set; } = false;

       
        [Required]
        [Display(Name = "Curso")]
        public int CursoId { get; set; }

        [ForeignKey("CursoId")]
        public Curso? Curso { get; set; }
    }
}
