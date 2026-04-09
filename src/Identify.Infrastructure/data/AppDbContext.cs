using Microsoft.EntityFrameworkCore;

namespace Identify.Infrastructure.data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
}