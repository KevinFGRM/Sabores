using System;
using System.Collections.Generic;

namespace Sabores.Models.Entities;

public partial class Paises
{
    public int IdPais { get; set; }

    public string Nombre { get; set; } = null!;

    public string Iso { get; set; } = null!;

    public string? Descripcion { get; set; }

    public virtual ICollection<Bebidas> Bebidas { get; set; } = new List<Bebidas>();
}
