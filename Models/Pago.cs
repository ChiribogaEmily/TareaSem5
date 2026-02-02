using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmilyAyuda.Models
{
    public class Pago
    {
        [Key]
        public int PagoId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, 999999.99)]
        [Display(Name = "Monto")]
        public decimal Monto { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de Pago")]
        public DateTime FechaPago { get; set; } = DateTime.Now;

        [Required]
        [Display(Name = "Método de Pago")]
        public string MetodoPago { get; set; } = "Efectivo";

        [StringLength(500)]
        [Display(Name = "Concepto")]
        public string Concepto { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Pagado")]
        public bool Pagado { get; set; } = true;


        [Required]
        [Display(Name = "Estudiante")]
        public int EstudianteId { get; set; }

        [ForeignKey("EstudianteId")]
        public Estudiante? Estudiante { get; set; }
    }
}
