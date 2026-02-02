using System.ComponentModel.DataAnnotations;

namespace EmilyAyuda.Models
{
    public class Curso
    {
        [Key]
        public int CursoId { get; set; }

        [Required(ErrorMessage = "El nombre del curso es requerido")]
        [StringLength(100)]
        [Display(Name = "Nombre del Curso")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción es requerida")]
        [StringLength(500)]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; } = string.Empty;

        [Required]
        [Range(1, 100)]
        [Display(Name = "Horas Semanales")]
        public int HorasSemanales { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de Inicio")]
        public DateTime FechaInicio { get; set; }

        [Required]
        [Display(Name = "Activo")]
        public bool Activo { get; set; } = true;

     
        public ICollection<Tarea> Tareas { get; set; } = new List<Tarea>();
        public ICollection<Asistencia> Asistencias { get; set; } = new List<Asistencia>();
    }
}
