namespace Khalti.PaymentSdk.Configuration;

/// <summary>
/// Specifies the target Khalti payment gateway environment.
/// </summary>
public enum KhaltiEnvironment
{
    /// <summary>
    /// Sandbox / Test environment (https://dev.khalti.com).
    /// </summary>
    Sandbox,

    /// <summary>
    /// Production / Live environment (https://khalti.com).
    /// </summary>
    Production,

    /// <summary>
    /// Live mode alias (https://khalti.com).
    /// </summary>
    Live = Production
}
