namespace IT_Hardware_Inventory_Management_System.Enums
{
    /// <summary>
    /// The 14 setup/master-data entity types this system manages.
    /// Used by SetupController so Swagger shows a dropdown instead of
    /// a free-text box (which is easy to mistype).
    /// </summary>
    public enum SetupEntityType
    {
        AssetType,
        AssetMake,
        Motherboard,
        Memory,
        Storage,
        OS,
        Vendor,
        Province,
        City,
        Location,
        Department,
        Office,
        Employee,
        LifecyclePolicy
    }
}