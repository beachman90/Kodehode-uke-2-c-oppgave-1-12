List<string> crew = new List<string> { "Bex", "Ivo", "Nia" };

// TODO: Endre listen etter instruksjonene.

crew.Add("Mira");
crew.Add("Sol");
crew.Remove("Bex");
Console.WriteLine($"Crew count: {crew.Count}");

foreach (string person in crew)
{
    System.Console.WriteLine(person);
}

// TODO: Skriv alle navn med en løkke.