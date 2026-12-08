using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoyoteFitGymWeb.Models
{
    [Table("Rutina")]
    public class Rutina
    {
        [Key]
        public int IdRutina { get; set; }

        [Required(ErrorMessage = "Debes seleccionar un socio.")]
        [Range(1, int.MaxValue, ErrorMessage = "Debes seleccionar un socio válido.")]
        [Display(Name = "Asignar a socio")]
        public int IdSocio { get; set; }

        [Required(ErrorMessage = "El nombre de la rutina es obligatorio.")]
        [StringLength(80, ErrorMessage = "El nombre no debe exceder 80 caracteres.")]
        [Display(Name = "Nombre de la rutina")]
        public string Nombre { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Fecha de asignación")]
        public DateTime FechaCreacion { get; set; } = DateTime.Today;

        // Control de Soft Delete (true = Activa, false = Inactiva)
        public bool Activa { get; set; } = true;

        [ForeignKey("IdSocio")]
        public Socio? Socio { get; set; }

        // Lista dinámica de ejercicios (Detalle)
        public List<EjercicioRutina> Ejercicios { get; set; } = new List<EjercicioRutina>();
    }
}
