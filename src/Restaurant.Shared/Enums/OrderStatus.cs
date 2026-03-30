namespace Restaurant.Shared.Enums;

/// <summary>
/// Represents the lifecycle of a customer's order from creation to fulfillment.
/// </summary>
public enum OrderStatus
{
    /// <summary>
    /// The order has been created and is awaiting preparation or payment.
    /// </summary>
    Pending = 0,

    /// <summary>
    /// The order is currently being prepared by the kitchen staff.
    /// </summary>
    InPreparation = 1,

    /// <summary>
    /// The food is ready to be served or picked up.
    /// </summary>
    Ready = 2,

    /// <summary>
    /// The order has been delivered to the customer and the service is complete.
    /// </summary>
    Completed = 3,

    /// <summary>
    /// The order was voided or cancelled due to an error or customer request.
    /// </summary>
    Canceled = 4
}