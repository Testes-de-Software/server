using Bit.Core.Billing.Organizations;
using Xunit;

namespace Bit.Core.Test.Billing.Organizations;

// ==================================================================================
// PTOSS Func 4 - OrganizationSeatCalculator.GetAvailableSeats (utilitario novo, via TDD)
//
// Padroniza a regra "assentos disponiveis = limite do plano - assentos ocupados",
// hoje duplicada inline e com semantica de borda inconsistente em varios pontos:
//   - null (Seats == null) => plano ilimitado => retorna null
//   - resultado nunca negativo (clamp em 0)
//
// Testes escritos ANTES da implementacao, em ciclos red-green.
// Combinam classes de equivalencia e analise de valor-limite.
// ==================================================================================
public class OrganizationSeatCalculatorTests
{
    // Ciclo 1 - EC: plano limitado, ocupados < limite -> diferenca
    [Fact]
    public void GetAvailableSeats_LimitedPlanWithRoom_ReturnsDifference()
    {
        var available = OrganizationSeatCalculator.GetAvailableSeats(seatLimit: 10, occupiedSeats: 3);

        Assert.Equal(7, available);
    }

    // Ciclo 2 - EC: plano ilimitado (limite == null) -> null
    [Fact]
    public void GetAvailableSeats_UnlimitedPlan_ReturnsNull()
    {
        var available = OrganizationSeatCalculator.GetAvailableSeats(seatLimit: null, occupiedSeats: 3);

        Assert.Null(available);
    }

    // Ciclo 3 - Valor-limite/robustez: ocupados > limite -> nunca negativo, retorna 0
    [Fact]
    public void GetAvailableSeats_OccupiedExceedsLimit_ReturnsZeroNotNegative()
    {
        var available = OrganizationSeatCalculator.GetAvailableSeats(seatLimit: 5, occupiedSeats: 8);

        Assert.Equal(0, available);
    }

    // Ciclo 4 - Valor-limite exato: ocupados == limite -> exatamente 0 (fronteira)
    [Fact]
    public void GetAvailableSeats_OccupiedEqualsLimit_ReturnsZero()
    {
        var available = OrganizationSeatCalculator.GetAvailableSeats(seatLimit: 8, occupiedSeats: 8);

        Assert.Equal(0, available);
    }
}
