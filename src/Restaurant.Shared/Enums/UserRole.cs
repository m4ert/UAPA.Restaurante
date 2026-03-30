using System.ComponentModel.DataAnnotations;

namespace Restaurant.Shared.Enums;

/// <summary>
/// Defines the different access levels and responsibilities 
/// within the restaurant management system.
/// </summary>
public enum UserRole : int
{
    /// <summary>
    /// System administrator with full access to reports, 
    /// configuration, and user management.
    /// </summary>
    [Display(Name = "Administrator")]
    Administrator = 1,
    
    /// <summary>
    /// Responsible for handling financial transactions, 
    /// processing payments, and closing daily registers.
    /// </summary>
    [Display(Name = "Cashier/Front Desk")]
    Cashier = 2,
    
    /// <summary>
    /// Manages table service, including taking customer orders, 
    /// coordinating with the kitchen, and ensuring guest satisfaction.
    /// </summary>
    [Display(Name = "Waiter/Server")]
    Server = 3,

    /// <summary>
    /// Responsible for food preparation and kitchen inventory management.
    /// </summary>
    KitchenStaff = 4
}