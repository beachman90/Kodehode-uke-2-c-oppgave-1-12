while (true)
{
    Console.Write("Command: ");
    string command = Console.ReadLine();

    if (command.ToLower() == "exit" || string.IsNullOrWhiteSpace(command))
    {
        break;
    }
    else
    {
        System.Console.WriteLine($"Recieved:{command}");
    }
    // TODO: Avslutt med break når command er EXIT eller null.
    // TODO: Ellers skriv Received: <command>.
}

Console.WriteLine("Receiver stopped.");
