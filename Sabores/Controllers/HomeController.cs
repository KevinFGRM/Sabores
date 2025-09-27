using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sabores.Models.Entities;
using Sabores.Models.ViewModels;

namespace Sabores.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            BebidasContext context = new BebidasContext();

            var vm = new IndexViewModel
            {
                Paises = context.Paises.Select(p => new PaisesModel
                {
                    Nombre = p.Nombre,
                    Iso = p.Iso,
                    Dscripcion = p.Descripcion ?? string.Empty,
                    Bebidas = p.Bebidas.Select(b => new BebidasModel
                    {
                        idBebida = b.IdBebida,
                        Nombre = b.Nombre
                    })
                })
            };
            return View(vm);
        }

        public IActionResult Bebida(string Id)
        {
            BebidasContext context = new BebidasContext();

                var vm = context.Bebidas
                    .Where(b => b.Nombre == Id).Include(x=> x.Pais)
                    .Select(b => new BebidaViewModel
                    {
                        IdBebida = b.IdBebida,
                        Nombre = b.Nombre,
                        NombrePais = b.Pais.Nombre,
                        isoPais = b.Pais.Iso,
                        RegionOrigen = b.RegionOrigen ?? "No disponible",
                        TipoBebida = b.TipoBebida ?? "No disponible",
                        GraduacionAlcoholica = b.GraduacionAlcoholica ?? "No disponible",
                        Descripcion = b.Descripcion ?? "No disponible",
                        IngredientesPrincipales = b.IngredientesPrincipales ?? "No disponible"
                    })
                    .FirstOrDefault();


            return View(vm);
        }
    }
}
