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

    [HttpGet]
    public async Task<IActionResult> CreateGame(VideojocDTO dto) {
        return await _videojocService.CreateGame(dto);
    }
}
