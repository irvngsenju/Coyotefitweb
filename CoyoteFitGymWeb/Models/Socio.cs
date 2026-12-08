using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoyoteFitGymWeb.Models
{
    [Table("Socio")]
    public class Socio
    {
        [Key]
        public int IdSocio { get; set; }

        [Required]
        [StringLength(120)]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Telefono { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string Correo { get; set; } = string.Empty;

        public DateTime FechaNacimiento { get; set; } = new DateTime(2000, 1, 1);

        [StringLength(150)]
        public string ContactoEmergencia { get; set; } = "Sin especificar";

        [StringLength(20)]
        public string TipoMembresia { get; set; } = "Mensual";

        public DateTime FechaVencimiento { get; set; } = DateTime.Today.AddMonths(1);

        public DateTime FechaRegistro { get; set; } = DateTime.Today;

        [StringLength(15)]
        public string Estado { get; set; } = "Activo";

        public ICollection<Rutina>? Rutinas { get; set; }

    }
}
