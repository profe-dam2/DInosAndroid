using System.Linq;
using Avalonia.Collections;
using DInos.Data;
using DInos.Models;

namespace DInos.Service;

public class SQLiteService
{
    // Crear la base de datos y sus tablas si no existen
    public SQLiteService()
    {
        using var db = new AppDbContext();
        db.Database.EnsureCreated();
    }

    // Insertar un dinosaurio en SQLite
    public void Insertar(Dinosaurio dinosaurio)
    {
        using var db = new AppDbContext();

        db.Dinosaurios.Add(dinosaurio);
        db.SaveChanges();
    }

    // Recuperar todos los dinosaurios como colección de Avalonia
    public AvaloniaList<Dinosaurio> ObtenerTodos()
    {
        using var db = new AppDbContext();

        return new AvaloniaList<Dinosaurio>(db.Dinosaurios.ToList());
    }

    // Modificar un dinosaurio existente
    public void Actualizar(Dinosaurio dinosaurio)
    {
        using var db = new AppDbContext();
        db.Dinosaurios.Update(dinosaurio);
        db.SaveChanges();
    }

    // Eliminar un dinosaurio
    public void Eliminar(Dinosaurio dinosaurio)
    {
        using var db = new AppDbContext();
        db.Dinosaurios.Remove(dinosaurio);
        db.SaveChanges();
    }
}