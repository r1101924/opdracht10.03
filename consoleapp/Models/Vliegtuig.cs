using System;

namespace consoleapp.Models;

public class Vliegtuig
{
    public string Code { get; }
    public string Type { get; }
    public int Zitplaatsen { get; }

    public Vliegtuig(string code, string type, int zitplaatsen)
    {
        Code = code;
        Type = type;
        Zitplaatsen = zitplaatsen;
    }

    public override string ToString()
    {
        return $"vliegtuig: {Code} ({Type}) met {Zitplaatsen} zitplaatsen";
    }
}


