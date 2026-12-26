using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Data;

public class AppDbContext : DbContext
{
    public DbSet<SinhVien> SinhVien => Set<SinhVien>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlite("Data Source=quanlysinhvien.db")
               .LogTo(Console.WriteLine,
                      [DbLoggerCategory.Database.Command.Name],
                      LogLevel.Information);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SinhVien>()
                    .HasIndex(sv => sv.MaSo)
                    .IsUnique();
    }
}