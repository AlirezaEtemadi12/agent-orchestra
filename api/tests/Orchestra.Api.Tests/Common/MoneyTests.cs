using Orchestra.Api.Common;

namespace Orchestra.Api.Tests.Common;

/// <summary>Plan 0015 D13: a sum over unknown values stays unknown, so a screen shows "—", not "$0.000".</summary>
public sealed class MoneyTests
{
    [Fact]
    public void All_unknown_is_unknown()
    {
        Money.SumMicros([null, null]).Should().BeNull();
    }

    [Fact]
    public void An_empty_sequence_is_unknown()
    {
        Money.SumMicros([]).Should().BeNull();
    }

    [Fact]
    public void One_known_value_is_the_sum()
    {
        Money.SumMicros([null, 5]).Should().Be(5);
    }

    [Fact]
    public void The_known_values_add_up()
    {
        Money.SumMicros([null, 5, 7]).Should().Be(12);
    }
}
