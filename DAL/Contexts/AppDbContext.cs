using ADMİNtask.Models;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace ADMİNtask.DAL.Contexts;

public class AppDbContext : DbContext 
{
     public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }
    public DbSet<Slider> sliders { get; set; }   
    
    
}
