using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace M3_MG_API_v4.Models;

public partial class Pessoa
{
    public int Id { get; set; }

    public string Nome { get; set; } = null!;

    public string? Telefone { get; set; }

    [JsonIgnore]
    public virtual Cliente? Cliente { get; set; }

    [JsonIgnore]
    public virtual ICollection<Endereco> Enderecos { get; set; } = new List<Endereco>();

    [JsonIgnore]
    public virtual Fornecedor? Fornecedor { get; set; }

    [JsonIgnore]
    public virtual Profissional? Profissional { get; set; }

    [JsonIgnore]
    public virtual Usuario? Usuario { get; set; }
}
