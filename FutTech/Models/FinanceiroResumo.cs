
namespace FutTech.Models;

public sealed class FinanceiroResumo
{
    public int Id { get; set; }

    public decimal RecebidoMesAtual { get; set; }
    public int Pendentes { get; set; }
    public decimal TotalAReceber { get; set; }
    public decimal TotalPago { get; set; }
}
