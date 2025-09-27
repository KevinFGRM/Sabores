using System;
using System.Collections.Generic;

namespace Sabores.Models.Entities;

public partial class Bebidas
{
    public int IdBebida { get; set; }

    public string Nombre { get; set; } = null!;

    public int PaisId { get; set; }

    public string? RegionOrigen { get; set; }

    public string? TipoBebida { get; set; }

    public string? GraduacionAlcoholica { get; set; }

    public string? Descripcion { get; set; }

    public string? IngredientesPrincipales { get; set; }

    public virtual Paises Pais { get; set; } = null!;
}
