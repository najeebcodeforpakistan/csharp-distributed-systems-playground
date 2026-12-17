var ledger = new Projection();
var first = new Credit("demo", 1, 100);
var second = new Credit("demo", 2, 40);
foreach (var message in new[] { second, first, first, second })
    Console.WriteLine($"v{message.Version}: {ledger.Apply(message)}, balance {ledger.Balance(message.Account)}");

public record Credit(string Account, long Version, long Cents);
public enum Delivery { Applied, Duplicate, Gap, Conflict }

public sealed class Projection
{
    private readonly Lock gate = new();
    private readonly Dictionary<string, (long Version, long Cents)> state = new();
    private readonly Dictionary<(string Account, long Version), long> history = new();

    public Delivery Apply(Credit credit)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(credit.Account);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(credit.Version);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(credit.Cents);
        lock (gate)
        {
            var key = (credit.Account, credit.Version);
            if (history.TryGetValue(key, out var original))
                return original == credit.Cents ? Delivery.Duplicate : Delivery.Conflict;
            var current = state.GetValueOrDefault(credit.Account);
            if (credit.Version != current.Version + 1) return Delivery.Gap;
            var next = checked(current.Cents + credit.Cents);
            history.Add(key, credit.Cents);
            state[credit.Account] = (credit.Version, next);
            return Delivery.Applied;
        }
    }

    public long Balance(string account)
    {
        lock (gate) return state.GetValueOrDefault(account).Cents;
    }
}
