using System.Globalization;

namespace Khalti.PaymentSdk.Models.Common;

/// <summary>
/// Represents monetary values in Nepalese Rupees (NPR) with exact minor-unit (Paisa) precision.
/// Prevents floating-point rounding errors in financial transactions.
/// </summary>
public readonly struct KhaltiMoney : IEquatable<KhaltiMoney>, IComparable<KhaltiMoney>
{
    private const long PaisaPerRupee = 100;

    /// <summary>
    /// Gets the monetary amount in Paisa (minor currency unit).
    /// </summary>
    public long Paisa { get; }

    /// <summary>
    /// Gets the monetary amount in Nepalese Rupees (major currency unit).
    /// </summary>
    public decimal Rupees => (decimal)Paisa / PaisaPerRupee;

    private KhaltiMoney(long paisa)
    {
        Paisa = paisa;
    }

    /// <summary>
    /// Creates a <see cref="KhaltiMoney"/> instance from Paisa (e.g., 1000 paisa = Rs. 10.00).
    /// </summary>
    public static KhaltiMoney FromPaisa(long paisa)
    {
        return new KhaltiMoney(paisa);
    }

    /// <summary>
    /// Creates a <see cref="KhaltiMoney"/> instance from Rupees (e.g., 10.50 rupees = 1050 paisa).
    /// </summary>
    public static KhaltiMoney FromRupees(decimal rupees)
    {
        var paisa = (long)Math.Round(rupees * PaisaPerRupee, MidpointRounding.AwayFromZero);
        return new KhaltiMoney(paisa);
    }

    /// <summary>
    /// Zero money constant.
    /// </summary>
    public static readonly KhaltiMoney Zero = new(0);

    public bool Equals(KhaltiMoney other) => Paisa == other.Paisa;
    public int CompareTo(KhaltiMoney other) => Paisa.CompareTo(other.Paisa);

    public override bool Equals(object? obj) => obj is KhaltiMoney other && Equals(other);
    public override int GetHashCode() => Paisa.GetHashCode();

    public static bool operator ==(KhaltiMoney left, KhaltiMoney right) => left.Equals(right);
    public static bool operator !=(KhaltiMoney left, KhaltiMoney right) => !left.Equals(right);
    public static bool operator <(KhaltiMoney left, KhaltiMoney right) => left.Paisa < right.Paisa;
    public static bool operator <=(KhaltiMoney left, KhaltiMoney right) => left.Paisa <= right.Paisa;
    public static bool operator >(KhaltiMoney left, KhaltiMoney right) => left.Paisa > right.Paisa;
    public static bool operator >=(KhaltiMoney left, KhaltiMoney right) => left.Paisa >= right.Paisa;

    public static KhaltiMoney operator +(KhaltiMoney left, KhaltiMoney right) => new(left.Paisa + right.Paisa);
    public static KhaltiMoney operator -(KhaltiMoney left, KhaltiMoney right) => new(left.Paisa - right.Paisa);

    public override string ToString()
    {
        return $"NPR {Rupees.ToString("N2", CultureInfo.InvariantCulture)} ({Paisa} Paisa)";
    }
}
