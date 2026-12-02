var tasks = new List<string>();

while (true)
{
    Console.Write("add / list / sort / quit: ");
    var command = Console.ReadLine();

    if (command == "add")
    {
        Console.Write("Task: ");
        tasks.Add(Console.ReadLine() ?? "");
    }
    else if (command == "list")
    {
        for (int i = 0; i < tasks.Count; i++)
            Console.WriteLine($"{i + 1}. {tasks[i]}");
    }
    else if (command == "sort")
    {
        tasks.Sort();
        Console.WriteLine("Sorted.");
    }
    else if (command == "quit")
    {
        break;
    }
}
