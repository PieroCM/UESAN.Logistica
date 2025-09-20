using System;
using System.Collections.Generic;

namespace UESAN.Logistica.API.Data;

public partial class Categoria
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Tipo { get; set; } = null!;
}
