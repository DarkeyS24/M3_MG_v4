using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace M3_MG_API_v4.Models;

public partial class Servico
{
    public int Id { get; set; }

    public string Nome { get; set; } = null!;

    public string? Descricao { get; set; }

    public decimal? PrecoBase { get; set; }

    [JsonIgnore]
    public virtual ICollection<Atendimento> Atendimentos { get; set; } = new List<Atendimento>();
}
