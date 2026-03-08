using System;

namespace consoleapp.Models;

using System.Collections.Generic;
using System.IO;


public static class FileOperations
{
    public static List<Vliegtuig> LeesVliegtuigen()
    {
        var lijst = new List<Vliegtuig>();

        foreach (var lijn in File.ReadAllLines("vliegtuigen.txt"))
        {
            var delen = lijn.Split(';');
            lijst.Add(new Vliegtuig(
                delen[0],
                delen[1],
                int.Parse(delen[2])
            ));
        }

        return lijst;
    }

    public static List<Luchthaven> LeesLuchthavens(List<Vliegtuig> vliegtuigen)
    {
        var luchthavens = new List<Luchthaven>();

        foreach (var lijn in File.ReadAllLines("luchthavens.txt"))
        {
            var delen = lijn.Split(';');
            var luchthaven = new Luchthaven(delen[0]);

            for (int i = 1; i < delen.Length; i++)
            {
                var vliegtuig = vliegtuigen.Find(v => v.Code == delen[i]);
                if (vliegtuig != null)
                    luchthaven.Vliegtuigen.Add(vliegtuig);
            }

            luchthavens.Add(luchthaven);
        }

        return luchthavens;
    }
}


