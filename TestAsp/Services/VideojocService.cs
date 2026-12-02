using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestAsp.Data;
using TestAsp.DTOs;

namespace TestAsp.Services;

public class VideojocService(VideojocsContext context) {

    public async Task<IActionResult> GetAll() {
        var list = await context.Videojocs.ToListAsync();
        return new OkObjectResult(list);
    }

    internal async Task<IActionResult> CreateGame(VideojocDTO dto) {
        throw new NotImplementedException();
    }
}
