using System;
using Microsoft.AspNetCore.Mvc;
using TestAsp.Services;

namespace TestAsp.Controllers;

[ApiController]
[Route("api/estudis")]
public class EstudiController(EstudiService estudiService) : ControllerBase {
    private readonly EstudiService _estudiService = estudiService;

    [HttpGet]
    public async Task<IActionResult> GetAll() {
        return await _estudiService.GetAll();
    }

    [HttpGet("{id:int}/videojocs")]
    public async Task<IActionResult> GetGames(int id) {
        return await _estudiService.GetGames(id);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteById(int id) {
        return await _estudiService.DeleteById(id);
    }
}
