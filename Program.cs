using System;
using System.Collections.Generic;

// Definimos qué es una Fruta
class Fruta
{
    public string Nombre { get; set; }
    public string Color { get; set; }
    public Fruta(string nombre, string color) { Nombre = nombre; Color = color; }
}

// Definimos qué es un Postre
class Postre
{
    public string Nombre { get; set; }
    public int Calorias { get; set; }
    public Postre(string nombre, int calorias) { Nombre = nombre; Calorias = calorias; }
}

class Program
{
    static void Main()
    {
        // 1. Lista de Frutas
        var frutas = new List<Fruta>
        {
            new Fruta("Manzana", "Rojo"),
            new Fruta("Plátano", "Amarillo"),
            new Fruta("Naranja", "Naranja")
        };

        // 2. Lista de Postres
        var postres = new List<Postre>
        {
            new Postre("Pastel de Chocolate", 500),
            new Postre("Helado de Vainilla", 250),
            new Postre("Ensalada de Frutas", 150)
        };

        // 3. Mostrar las listas en la terminal
        Console.WriteLine("--- LISTA DE FRUTAS ---");
        foreach (var f in frutas)
        {
            Console.WriteLine($"- Fruta: {f.Nombre} ({f.Color})");
        }

        Console.WriteLine("\n--- LISTA DE POSTRES ---");
        foreach (var p in postres)
        {
            Console.WriteLine($"- Postre: {p.Nombre} ({p.Calorias} cal)");
        }
    }
}