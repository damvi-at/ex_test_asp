using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestAsp.Data;

namespace TestAsp.Services;

public class EstudiService(VideojocsContext context) {

    public async Task<IActionResult> GetAll() {
        var list = await context.Estudis.ToListAsync();
        return new OkObjectResult(list);
    }

    public async Task<IActionResult> GetGames(int id) {
        var studio = context.Estudis.FirstOrDefault(s => s.EstudiID == id);
        if (studio == null) {
            return new NotFoundObjectResult("Couldn't find Studio with provided ID");
        }

        var gamesList = studio.Videojocs.OrderBy(v => v.DataLlancament);

        return new OkObjectResult(gamesList);
    }
}
