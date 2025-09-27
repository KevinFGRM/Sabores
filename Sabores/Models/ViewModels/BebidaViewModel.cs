using Sabores.Models.Entities;

namespace Sabores.Models.ViewModels
{
    public class BebidaViewModel
    {
        public int IdBebida { get; set; }

        public string Nombre { get; set; } = null!;

        public string NombrePais { get; set; } = null!;
        public string isoPais { get; set; } = null!;

        public string? RegionOrigen { get; set; }

        public string? TipoBebida { get; set; }

        public string? GraduacionAlcoholica { get; set; }

        public string? Descripcion { get; set; }

        public string? IngredientesPrincipales { get; set; }

    }
}
