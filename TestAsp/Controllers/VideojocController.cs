using System;
using Microsoft.AspNetCore.Mvc;
using TestAsp.DTOs;
using TestAsp.Services;

namespace TestAsp.Controllers;

[ApiController]
[Route("api/videojocs")]
public class VideojocController : ControllerBase {
    private readonly VideojocService _videojocService;

    public VideojocController(VideojocService videojocService) {
        _videojocService = videojocService;
    }

    [HttpGet("plataforma/{plataforma}/{preuMax}")]
    public async Task<IActionResult> GetGamesByPlatformAndMaxPrice(string plataforma, int preuMax) {
        return await _videojocService.GetGamesByPlatformAndMaxPrice(plataforma, preuMax);
    }

    [HttpPost]
    public async Task<IActionResult> CreateGame(VideojocDTO dto) { // [FromBody] is implicit
        return await _videojocService.CreateGame(dto);
    }

    [HttpPut("{id:int}/rebaixa/{percentatge:decimal}")]
    public async Task<IActionResult> DiscountGame(int id, decimal percentatge) { // [FromBody] is implicit
        return await _videojocService.DiscountGame(id, percentatge);
    }
}
