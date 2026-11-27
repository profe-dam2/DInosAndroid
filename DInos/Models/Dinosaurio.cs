using System;

namespace DInos.Models;

public class Dinosaurio
{
    // Identificador único generado al crear cada dinosaurio
    public string Id { get; set; } = Guid.NewGuid().ToString();

    // Datos almacenados de cada dinosaurio .
    public string Nombre { get; set; } = "";
    public string Especie { get; set; } = "";
    public double Peso { get; set; }
}