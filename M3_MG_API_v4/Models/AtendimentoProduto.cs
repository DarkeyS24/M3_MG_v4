using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace M3_MG_API_v4.Models;

public partial class AtendimentoProduto
{
    public int Id { get; set; }

    public int AtendimentoId { get; set; }

    public int ProdutoId { get; set; }

    public int Quantidade { get; set; }

    [JsonIgnore]
    public virtual Atendimento Atendimento { get; set; } = null!;

    [JsonIgnore]
    public virtual Produto Produto { get; set; } = null!;
}
