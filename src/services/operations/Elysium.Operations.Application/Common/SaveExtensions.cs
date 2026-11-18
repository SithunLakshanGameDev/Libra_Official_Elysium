using Microsoft.EntityFrameworkCore;

namespace Elysium.Operations.Application.Common;

public static class SaveExtensions
{
    /// <summary>Saves and converts concurrency / uniqueness failures into a controlled 409 Conflict.</summary>
    public static async Task SaveOrConflictAsync(this IOperationsDbContext db, CancellationToken ct = default)
    {
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateConcurrencyException)
        { throw new ConflictException("The record was modified by someone else. Reload and try again."); }
        catch (DbUpdateException)
        { throw new ConflictException("The change conflicts with existing data (for example a duplicate)."); }
    }
}
