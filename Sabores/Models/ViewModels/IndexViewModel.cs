namespace Sabores.Models.ViewModels
{
    public class IndexViewModel
    {
        public IEnumerable<PaisesModel> Paises { get; set; } = null!;
    }
    public class PaisesModel
    {
        public string Nombre { get; set; } = null!;
        public string Iso { get; set; } = null!;
        public string Dscripcion { get; set; } = null!;
        public IEnumerable<BebidasModel> Bebidas { get; set; } = null!;

    }
    public class BebidasModel
    {
        public int idBebida { get; set; }
        public string Nombre { get; set; } = null!;
    }
}
