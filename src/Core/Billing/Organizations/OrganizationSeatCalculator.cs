namespace Bit.Core.Billing.Organizations;

/// <summary>
/// Calculo centralizado de "assentos disponiveis" de uma organizacao.
/// Hoje essa conta (Seats - assentos ocupados) esta replicada inline em varios
/// pontos do codigo, cada um com tratamento de borda diferente. Esta classe padroniza
/// a regra em um unico lugar testado.
/// </summary>
public static class OrganizationSeatCalculator
{
    public static int? GetAvailableSeats(int? seatLimit, int occupiedSeats) =>
        seatLimit.HasValue ? Math.Max(0, seatLimit.Value - occupiedSeats) : null;
}
