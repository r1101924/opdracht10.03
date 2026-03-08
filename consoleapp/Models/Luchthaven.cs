using System;

namespace consoleapp.Models;

using System.Collections.Generic;


public class Luchthaven
{
    public string Naam { get; }
    public List<Vliegtuig> Vliegtuigen { get; }

    public Luchthaven(string naam)
    {
        Naam = naam;
        Vliegtuigen = new List<Vliegtuig>();
    }
}
