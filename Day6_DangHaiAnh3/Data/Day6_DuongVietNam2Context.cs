using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Day6_DuongVietNam2.Models;

public class Day6_DuongVietNam2Context(DbContextOptions<Day6_DuongVietNam2Context> options) : IdentityDbContext(options)
{
    public DbSet<Day6_DuongVietNam2.Models.Genre> Genre { get; set; } = default!;
    public DbSet<Day6_DuongVietNam2.Models.Movie> Movie { get; set; } = default!;

}
