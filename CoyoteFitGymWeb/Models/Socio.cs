using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoyoteFitGymWeb.Models
{
    [Table("Socio")]
    public class Socio
    {
        [Key]
        public int IdSocio { get; set; }

        [Required(ErrorMessage = "El nombre completo es obligatorio.")]
        [StringLength(120)]
        [Display(Name = "Nombre completo")]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [StringLength(20)]
        [Display(Name = "Teléfono")]
        public string Telefono { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [StringLength(150)]
        [EmailAddress(ErrorMessage = "Escribe un correo válido.")]
        [Display(Name = "Correo electrónico")]
        public string Correo { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Fecha de nacimiento")]
        public DateTime FechaNacimiento { get; set; } = new DateTime(2000, 1, 1);

        [StringLength(150)]
        [Display(Name = "Contacto de emergencia")]
        public string ContactoEmergencia { get; set; } = "Sin especificar";

        [StringLength(20)]
        [Display(Name = "Tipo de membresía")]
        public string TipoMembresia { get; set; } = "Mensual";

        [DataType(DataType.Date)]
        [Display(Name = "Vence")]
        public DateTime FechaVencimiento { get; set; } = DateTime.Today.AddMonths(1);

        [DataType(DataType.Date)]
        [Display(Name = "Fecha de registro")]
        public DateTime FechaRegistro { get; set; } = DateTime.Today;

        // "Activo" o "Baja" (baja lógica, igual que en Rutinas)
        [StringLength(15)]
        public string Estado { get; set; } = "Activo";

        public ICollection<Rutina>? Rutinas { get; set; }

        // ---- Calculados (no se guardan en la base de datos) ----

        /// <summary>Vigente, Por vencer (vence en 7 días o menos), Vencida o Baja.</summary>
        [NotMapped]
        public string EstadoMembresia
        {
            get
            {
                if (Estado == "Baja") return "Baja";
                var hoy = DateTime.Today;
                if (FechaVencimiento.Date < hoy) return "Vencida";
                if (FechaVencimiento.Date < hoy.AddDays(8)) return "Por vencer";
                return "Vigente";
            }
        }

        [NotMapped]
        public bool EstaDeBaja => Estado == "Baja";
    }
}
