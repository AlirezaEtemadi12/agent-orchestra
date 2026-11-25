namespace Orchestra.Api.Common;

/// <summary>Plan 0015 D13: a sum over unknown values stays unknown. LINQ's <c>Sum</c> turns a sequence
/// of nulls into 0, which a screen then shows as "$0.000" instead of "—".</summary>
public static class Money
{
    public static long? SumMicros(IEnumerable<long?> values)
    {
        long? total = null;

        foreach (var value in values)
        {
            if (value is null)
            {
                continue;
            }

            total = (total ?? 0) + value.Value;
        }

        return total;
    }
}
