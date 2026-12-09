namespace CoyoteFitGymWeb.Models
{
    public class PanelViewModel
    {
        public int SociosActivos { get; set; }
        public int MembresiasPorVencer { get; set; }
        public List<Socio> Pendientes { get; set; } = new();
    }

    public class PlanResumen
    {
        public MembresiaPlan Plan { get; set; } = null!;
        public int SociosConPlan { get; set; }
    }

    public class MembresiasViewModel
    {
        public List<PlanResumen> Planes { get; set; } = new();
        public int Vigentes { get; set; }
        public int PorVencer { get; set; }
        public int Vencidas { get; set; }
        public string Filtro { get; set; } = "Todas";
        public List<Socio> Pendientes { get; set; } = new();
    }
}
