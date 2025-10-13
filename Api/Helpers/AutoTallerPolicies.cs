namespace Api.Helpers;

/// <summary>
/// Políticas de autorización específicas para AutoTallerManager
/// </summary>
public static class AutoTallerPolicies
{
    // Políticas generales
    public const string AdminOnly = "AdminOnly";
    public const string StaffOnly = "StaffOnly"; // Admin + Mecánico + Recepcionista
    
    // Gestión de usuarios
    public const string CanManageUsers = "CanManageUsers"; // Solo Admin
    
    // Gestión de inventario (repuestos)
    public const string CanManageInventory = "CanManageInventory"; // Solo Admin
    public const string CanViewInventory = "CanViewInventory"; // Admin + Mecánico
    
    // Gestión de órdenes de servicio
    public const string CanCreateOrders = "CanCreateOrders"; // Admin + Recepcionista
    public const string CanUpdateOrders = "CanUpdateOrders"; // Admin + Mecánico
    public const string CanViewOrders = "CanViewOrders"; // Admin + Mecánico + Recepcionista
    
    // Gestión de clientes y vehículos
    public const string CanManageClients = "CanManageClients"; // Admin + Recepcionista
    public const string CanViewClients = "CanViewClients"; // Admin + Mecánico + Recepcionista
    
    // Facturación
    public const string CanGenerateInvoices = "CanGenerateInvoices"; // Admin + Mecánico
    public const string CanViewInvoices = "CanViewInvoices"; // Admin + Mecánico + Recepcionista
    
    // Reportes e informes
    public const string CanViewReports = "CanViewReports"; // Solo Admin
}

/// <summary>
/// Roles del sistema AutoTallerManager
/// </summary>
public static class AutoTallerRoles
{
    public const string Admin = "Admin";
    public const string Mecanico = "Mecánico";
    public const string Recepcionista = "Recepcionista";
    public const string Cliente = "Cliente";
}