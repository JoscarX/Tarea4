namespace ProductManagement.Web.Services;

public record InventoryResult(int? Stock, string? ErrorField = null, string? Error = null);
