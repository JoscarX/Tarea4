using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ProductManagement.Web.Services;

internal static class CatalogRules
{
    public static string Normalize(string name) => name.Trim().ToUpperInvariant();

    public static bool IsDuplicate(DbUpdateException exception) =>
        exception.InnerException is SqlException { Number: 2601 or 2627 };
}
