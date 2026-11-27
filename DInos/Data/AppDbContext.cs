using System;
using System.IO;
using DInos.Models;
using Microsoft.EntityFrameworkCore;

namespace DInos.Data;

public class AppDbContext : DbContext
{
    // Tabla de dinosaurios gestionada por Entity Framework
    public DbSet<Dinosaurio> Dinosaurios { get; set; } = null!;

    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
    {
        // Carpeta privada de la aplicación (Windows y Android)
        string carpeta = Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData);

        // Crear la carpeta si todavía no existe
        Directory.CreateDirectory(carpeta);

        // Ruta del archivo SQLite local
        string ruta = Path.Combine(carpeta, "dinosaurios.db");

        // Utilizar SQLite como proveedor de Entity Framework
        optionsBuilder.UseSqlite($"Data Source={ruta}");
    }
}