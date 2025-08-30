using System;
using System.Collections.Generic;

namespace M3_MG_API_v4.Models;

public partial class Usuario
{
    public int Id { get; set; }

    public string Login { get; set; } = null!;

    public string SenhaHash { get; set; } = null!;

    public string Perfil { get; set; } = null!;

    public virtual Pessoa IdNavigation { get; set; } = null!;
}
