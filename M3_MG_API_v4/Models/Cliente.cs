using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace M3_MG_API_v4.Models;

public partial class Cliente
{
    public int Id { get; set; }

    public DateOnly DataNascimento { get; set; }

    public string Cpf { get; set; } = null!;

    public int? ResponsavelId { get; set; }

    [JsonIgnore]
    public virtual ICollection<Atendimento> Atendimentos { get; set; } = new List<Atendimento>();

    [JsonIgnore]
    public virtual ICollection<DoseProduto> DoseProdutos { get; set; } = new List<DoseProduto>();

    public virtual Pessoa IdNavigation { get; set; } = null!;

    [JsonIgnore]
    public virtual ICollection<Cliente> InverseResponsavel { get; set; } = new List<Cliente>();

    [JsonIgnore]
    public virtual Cliente? Responsavel { get; set; }
}
