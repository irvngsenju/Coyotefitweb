using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoyoteFitGymWeb.Models
{
    [Table("EjercicioRutina")]
    public class EjercicioRutina
    {

        [Key]
        public int IdEjercicioRutina { get; set; }

        public int IdRutina { get; set; }

        public int Orden { get; set; } = 1;

        [Required(ErrorMessage = "El nombre del ejercicio es obligatorio.")]
        [StringLength(80)]
        [Display(Name = "Ejercicio")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Indica las series.")]
        [Range(1, 50, ErrorMessage = "Las series deben ser mayores a 0.")]
        public int Series { get; set; }

        [Required(ErrorMessage = "Indica las repeticiones.")]
        [Range(1, 200, ErrorMessage = "Las repeticiones deben ser mayores a 0.")]
        public int Repeticiones { get; set; }

        [ForeignKey("IdRutina")]
        public Rutina? Rutina { get; set; }
    }
}
