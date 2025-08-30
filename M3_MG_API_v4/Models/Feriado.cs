using System;
using System.Collections.Generic;

namespace M3_MG_API_v4.Models;

public partial class Feriado
{
    public int Id { get; set; }

    public DateOnly DataFeriado { get; set; }
}
