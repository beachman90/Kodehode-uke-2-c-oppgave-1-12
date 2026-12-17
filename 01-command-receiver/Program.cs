while (true)
{
    Console.Write("Command: ");
    string? command = Console.ReadLine();

    if (command == null || command.ToUpper() == "EXIT")
    {
        break;
    }

    Console.WriteLine($"Received: {command}");
}

Console.WriteLine("Receiver stopped.");