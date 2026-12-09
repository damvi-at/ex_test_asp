# Async with EF Core

**Rule of thumb:** if the call goes to the database and EF Core has an `...Async` version of it, use that version with `await`.

| Make async | Don't make async |
| :-- | :-- |
| Calls that run the query and return a result: `ToListAsync`, `FirstOrDefaultAsync`, `FindAsync`, `AnyAsync`, `CountAsync`, `SingleAsync`, `SumAsync`... | Calls that only build the query: `Where`, `OrderBy`, `Select`, `Include` (nothing runs until a call like `ToListAsync`) |
| `SaveChangesAsync` | `Add`, `Remove`, and setting properties (they only change what EF tracks in memory; the DB is touched at `SaveChanges`) |
| | LINQ on something already in memory, such as a `List` or a navigation like `studio.Videojocs.Count` (lazy loading has no async version, which is why the class solution leaves it as is) |

**Quick check:** hover over the call. If it runs on an `IQueryable` (`context.Something...`), it hits the DB, so use the async version. If it runs on an `IEnumerable` or `ICollection`, it's in memory, so leave it sync.

## Example

```csharp
var studio = await context.Estudis.FindAsync(id);          // DB → async
if (studio == null) return new NotFoundObjectResult("...");

if (studio.Videojocs.Count > 0)                            // lazy-loaded navigation → sync
    return new ConflictObjectResult("...");

context.Estudis.Remove(studio);                            // only marks it → sync
await context.SaveChangesAsync();                          // DB → async
return new NoContentResult();
```
