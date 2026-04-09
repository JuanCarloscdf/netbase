using Identify.Infrastructure.data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Identify.API.controllers;

[ApiController]
[Route("api/[controller]")]
public class DbTest(AppDbContext context) : ControllerBase
{
    private readonly AppDbContext _context = context;

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        try
        {
            var conection = _context.Database.GetDbConnection();
            await using var connection = conection;
            await connection.OpenAsync();
            if (connection.State == System.Data.ConnectionState.Open)
            {
                return Ok("Database connection successful");
            }
            else
            {
                return StatusCode(500, "Failed to open database connection");
            }
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error connecting to the database", error = ex.Message });
        }
    }
}