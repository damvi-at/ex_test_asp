using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestAsp.Data;
using TestAsp.DTOs;
using TestAsp.Models;

namespace TestAsp.Services;

public class VideojocService(VideojocsContext context) {

    public async Task<IActionResult> GetAll() {
        var list = await context.Videojocs.ToListAsync();
        return new OkObjectResult(list);
    }

    internal async Task<IActionResult> GetGamesByPlatformAndMaxPrice(string platformString, int maxPrice) {
        if (Enum.TryParse<Plataforma>(platformString, ignoreCase: true, out var platform) || !Enum.IsDefined(platform)) {
            Console.WriteLine($"Parsed successfully: {platform}");
        } else {
            return new BadRequestObjectResult("Provided platform doesn't exist");
        }

        var games = await context.Videojocs
        .Where(v => v.Plataforma == platform && v.Preu <= maxPrice)
        .OrderBy(v => v.Preu)
        .ToListAsync();

        return new OkObjectResult(games);
    }

    internal async Task<IActionResult> CreateGame(VideojocDTO dto) {
        // dto auto checks for itself?

        if (Enum.TryParse<Plataforma>(dto.Plataforma, ignoreCase: true, out var platform) || !Enum.IsDefined(platform)) {
            Console.WriteLine($"Parsed successfully: {platform}");
        } else {
            return new BadRequestObjectResult("Provided platform doesn't exist");
        }

        var studioToAssign = await context.Estudis.FindAsync(dto.EstudiID); // instead of `FirstOrDefault(e => e.EstudiId == dto.EstudiID)`
        if (studioToAssign == null) {
            return new NotFoundObjectResult("Provided studio doesn't exist");
        }

        if (studioToAssign.Videojocs.Any(v => v.Titol == dto.Titol && v.Plataforma == platform)) {
            return new ConflictObjectResult("Provided platform already has a game with this title and platform");
        }

        var newGame = new Videojoc {
            Titol = dto.Titol,
            Preu = dto.Preu,
            Plataforma = platform,
            DataLlancament = dto.DataLlancament,
            Estudi = studioToAssign
        };

        context.Videojocs.Add(newGame);
        await context.SaveChangesAsync();

        return new ObjectResult(newGame) { StatusCode = StatusCodes.Status201Created };
        // return new CreatedResult($"/api/videojocs/{newGame.VideojocID}", newGame);
        // return new CreatedAtActionResult("GetById", "Videojoc", new { id = newGame.VideojocID }, newGame);
    }

    internal async Task<IActionResult> DiscountGame(int id, decimal percentage) {
        var game = await context.Videojocs.FindAsync(id); // instead of `FirstOrDefault(v => v.VideojocID == id)`
        if (game == null) {
            return new NotFoundObjectResult("Couldn't find a game with provided id");
        }

        if (percentage < 1 || percentage > 90) {
            return new BadRequestObjectResult("Provided percentage must be between 1 and 90");
        }

        if (game.Preu == 0) {
            return new ConflictObjectResult("Cannot discount a free game"); // 409
        }

        var previousPrice = game.Preu;

        game.Preu = Math.Round(game.Preu - game.Preu * (percentage / 100), 2);

        context.SaveChanges();

        return new OkObjectResult($"Success discouting: {previousPrice} -> {game.Preu}");
    }
}
