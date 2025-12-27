using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ReservaHora.Models;

public partial class AppDbContext : DbContext
{
    internal static IConfigurationRoot config;
    public static void Configure(IConfigurationRoot configuration)
    {
        config = configuration;

    }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var ConextionString = config.GetConnectionString("DefaultConnection");
            optionsBuilder.UseSqlServer(ConextionString);
        }
    }
}
