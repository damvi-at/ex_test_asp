# HTTP status codes in ASP.NET Core

In a **service** you build the result object yourself (`new XxxResult(...)`).
In a **controller** you can use the `ControllerBase` helper instead.

| Code | Meaning      | Service object                                                   | Controller helper                                                            | Typical use                                                                          |
| :--- | :----------- | :--------------------------------------------------------------- | :--------------------------------------------------------------------------- | :----------------------------------------------------------------------------------- |
| 200  | OK           | `new OkObjectResult(body)` / `new OkResult()`                    | `Ok(body)` / `Ok()`                                                          | GET that found data, PUT that updated                                                |
| 201  | Created      | `new ObjectResult(body) { StatusCode = 201 }` (class solution) / `new CreatedResult(location, body)` | `Created(location, body)` / `CreatedAtAction(nameof(Get), new { id }, body)` | POST that created something                                                          |
| 204  | No Content   | `new NoContentResult()`                                          | `NoContent()`                                                                | DELETE that worked (no body)                                                         |
| 400  | Bad Request  | `new BadRequestObjectResult(msg)` / `new BadRequestResult()`     | `BadRequest(msg)`                                                            | Invalid input: bad enum value, out-of-range number, DTO fails validation             |
| 401  | Unauthorized | `new UnauthorizedObjectResult(msg)` / `new UnauthorizedResult()` | `Unauthorized()`                                                             | Not logged in                                                                        |
| 403  | Forbidden    | `new ForbidResult()`                                             | `Forbid()`                                                                   | Logged in but not allowed                                                            |
| 404  | Not Found    | `new NotFoundObjectResult(msg)` / `new NotFoundResult()`         | `NotFound(msg)`                                                              | The resource **or a referenced one** (e.g. the FK `EstudiID`) doesn't exist          |
| 409  | Conflict     | `new ConflictObjectResult(msg)` / `new ConflictResult()`         | `Conflict(msg)`                                                              | Valid request that clashes with current state: duplicate, has children, already free |
| 500  | Server Error | `new ObjectResult(msg) { StatusCode = 500 }`                     | `StatusCode(500, msg)`                                                       | Unexpected failure                                                                   |

Any code: `new ObjectResult(body) { StatusCode = 418 }` or `StatusCode(418, body)` in a controller. You can also use the `StatusCode` enum: `StatusCodes.Status418ImATeapot`.

## Picking between 400, 404 and 409

- **400**: the request itself is wrong; you can tell without looking at the DB.
- **404**: the request is fine, but an ID in it doesn't exist in the DB.
- **409**: the request is fine and the IDs exist, but doing it would break a rule given what's already in the DB.

## Automatic 400

With `[ApiController]` on the controller, a DTO that fails its data annotations (`[Required]`, `[Range]`, `[MaxLength]`...) returns 400 before your method runs. You don't need to check it yourself.

## 201 example

```csharp
context.Videojocs.Add(newGame);
await context.SaveChangesAsync();
return new CreatedResult($"/api/videojocs/{newGame.VideojocID}", newGame);
```
