using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CardGameStore.Models.PostgreSQL;

[Index(nameof(UserId), nameof(Restante), Name = "ix_pontos_lotes_cliente")]
[Index(nameof(VenceEm), Name = "ix_pontos_lotes_validade")]
[Table("pontos_lotes")]
public class PontosLote
{
    [Key, Column("id")] public Guid Id { get; set; } = Guid.NewGuid();
    [Column("user_id")] public Guid UserId { get; set; }
    [ConcurrencyCheck, Column("restante")] public int Restante { get; set; }
    [Column("vence_em")] public DateTime VenceEm { get; set; }
}

// Uma linha por lote atingido. A sequência também impede dois lançamentos simultâneos
// de partirem do mesmo saldo (inclusive dois primeiros ganhos).
[Index(nameof(UserId), nameof(Ordem), IsUnique = true, Name = "ux_pontos_ordem")]
[Index(nameof(UserId), nameof(Origem), Name = "ix_pontos_origem")]
[Table("pontos_movimentos")]
public class PontosMovimento
{
    [Key, Column("id")] public Guid Id { get; set; } = Guid.NewGuid();
    [Column("user_id")] public Guid UserId { get; set; }
    [Column("lote_id")] public Guid LoteId { get; set; }
    [Column("ordem")] public int Ordem { get; set; }
    [Column("tipo")] public string Tipo { get; set; } = "";
    [Column("origem")] public string Origem { get; set; } = "";
    [Column("quantidade")] public int Quantidade { get; set; }
    [Column("saldo")] public int Saldo { get; set; }
    [Column("quando")] public DateTime Quando { get; set; }
    [Column("vence_em")] public DateTime VenceEm { get; set; }
    [Column("responsavel")] public Guid? Responsavel { get; set; }
    [Column("motivo")] public string? Motivo { get; set; }
}

[Table("pontos_avisos")]
public class PontosAviso
{
    [Key, Column("id")] public string Id { get; set; } = "";
    [Column("criado_em")] public DateTime CriadoEm { get; set; }
}
