namespace CoyoteFitGymWeb.Models
{
    /// <summary>Plan de membresía. Es un catálogo fijo en código, no requiere tabla nueva.</summary>
    public record MembresiaPlan(string Nombre, int Meses)
    {
        public string Duracion => Meses == 1 ? "1 mes" : $"{Meses} meses";
    }

    public static class MembresiaPlanes
    {
        public static readonly IReadOnlyList<MembresiaPlan> Todos = new List<MembresiaPlan>
        {
            new("Mensual", 1),
            new("Trimestral", 3),
            new("Semestral", 6),
            new("Anual", 12)
        };

        public static MembresiaPlan? Buscar(string? nombre) =>
            Todos.FirstOrDefault(p => string.Equals(p.Nombre, nombre, StringComparison.OrdinalIgnoreCase));

        /// <summary>
        /// Si la membresía aún está vigente, la renovación se suma a la fecha de vencimiento actual;
        /// si ya venció, se cuenta desde hoy.
        /// </summary>
        public static DateTime BaseRenovacion(DateTime fechaVencimiento) =>
            fechaVencimiento.Date > DateTime.Today ? fechaVencimiento.Date : DateTime.Today;

        public static DateTime NuevoVencimiento(DateTime fechaVencimientoActual, MembresiaPlan plan) =>
            BaseRenovacion(fechaVencimientoActual).AddMonths(plan.Meses);
    }
}
