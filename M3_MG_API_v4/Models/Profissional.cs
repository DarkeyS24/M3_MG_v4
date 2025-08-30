using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace M3_MG_API_v4.Models;

public partial class Profissional
{
    public int Id { get; set; }

    public string TipoProfissional { get; set; } = null!;

    public string? ConselhoRegistro { get; set; }

    public string Cpf { get; set; } = null!;

    [JsonIgnore]
    public virtual ICollection<Atendimento> Atendimentos { get; set; } = new List<Atendimento>();

    public virtual Pessoa IdNavigation { get; set; } = null!;
}
