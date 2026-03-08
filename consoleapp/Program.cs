using System;
using System.Collections.Generic;


List<Vliegtuig> vliegtuigen = FileOperations.LeesVliegtuigen();
List<Luchthaven> luchthavens = FileOperations.LeesLuchthavens(vliegtuigen);

foreach (var luchthaven in luchthavens)
{
    Console.WriteLine(
        $"Luchthaven: {luchthaven.Naam} ({luchthaven.Vliegtuigen.Count} toestellen)"
    );

    foreach (var vliegtuig in luchthaven.Vliegtuigen)
    {
        Console.WriteLine(vliegtuig);
    }

    Console.WriteLine();
}

