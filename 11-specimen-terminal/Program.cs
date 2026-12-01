List<string> specimens = new List<string>();

while (true)
{
    Console.Write("Command (ADD/REMOVE/LIST/COUNT/QUIT): ");
    string? command = Console.ReadLine()?.ToUpper().Trim();

    // TODO: Implementer kommandoene.
    // Tips: specimens må IKKE opprettes på nytt inne i løkken.

    if (command == "QUIT" || command == null)
    {
        break;
    }

    switch (command)
    {
        case "ADD":
            System.Console.WriteLine("Add name:");
            string nameAdd = Console.ReadLine();
            specimens.Add(nameAdd);
            break;

        case "REMOVE":
            System.Console.WriteLine("Remove name:");
            string nameRemove = Console.ReadLine();
            specimens.Remove(nameRemove);
            break;

        case "LIST":
            foreach (string specimen in specimens)
            {
                System.Console.WriteLine(specimen);
            }
            break;

        case "COUNT":
            System.Console.WriteLine(specimens.Count);
            break;

        default:
            System.Console.WriteLine("Unknown command");
            break;
    }
}