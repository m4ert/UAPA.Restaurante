namespace Restaurant.Shared.Enums;

/// <summary>
/// Represents the current physical and operational status 
/// of a dining table within the establishment.
/// </summary>
public enum TableStatus
{
    /// <summary>
    /// The table is clean, available, and ready for new guests.
    /// </summary>
    Available = 0,
    
    /// <summary>
    /// Guests are currently seated at the table and 
    /// may have active orders in progress.
    /// </summary>
    Occupied = 1,
}