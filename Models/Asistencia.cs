using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmilyAyuda.Models
{
    public class Asistencia
    {
        [Key]
        public int AsistenciaId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha")]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required]
        [Display(Name = "Presente")]
        public bool Presente { get; set; } = true;

        [StringLength(200)]
        [Display(Name = "Observaciones")]
        public string Observaciones { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Time)]
        [Display(Name = "Hora de Registro")]
        public TimeSpan HoraRegistro { get; set; } = DateTime.Now.TimeOfDay;

        [Required]
        [Display(Name = "Justificada")]
        public bool Justificada { get; set; } = false;

        
        [Required]
        [Display(Name = "Estudiante")]
        public int EstudianteId { get; set; }

        [ForeignKey("EstudianteId")]
        public Estudiante? Estudiante { get; set; }

        
        [Required]
        [Display(Name = "Curso")]
        public int CursoId { get; set; }

        [ForeignKey("CursoId")]
        public Curso? Curso { get; set; }
    }
}
