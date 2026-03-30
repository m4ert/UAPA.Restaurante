namespace Restaurant.Shared.Enums;

/// <summary>
/// Defines the financial state of an order's transaction 
/// to ensure accurate accounting and auditing.
/// </summary>
public enum PaymentStatus
{
    /// <summary>
    /// The bill has been generated, but no payment has been 
    /// received from the customer yet.
    /// </summary>
    Pending = 0,
    
    /// <summary>
    /// The full amount has been successfully processed 
    /// and the transaction is complete.
    /// </summary>
    Paid = 2,
}