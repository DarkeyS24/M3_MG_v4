using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace M3_MG_API_v4.Models;

public partial class Produto
{
    public int Id { get; set; }

    public string Nome { get; set; } = null!;

    public string Tipo { get; set; } = null!;

    public int FornecedorId { get; set; }

    [JsonIgnore]
    public virtual ICollection<AtendimentoProduto> AtendimentoProdutos { get; set; } = new List<AtendimentoProduto>();

    [JsonIgnore]
    public virtual ICollection<DoseProduto> DoseProdutos { get; set; } = new List<DoseProduto>();

    [JsonIgnore]
    public virtual Fornecedor Fornecedor { get; set; } = null!;
}
