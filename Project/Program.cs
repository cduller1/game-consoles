var registry = new Registry();
ProjectContext db = new ProjectContext();

registry.Add(registry.NewItem("Xbox One"));
registry.Add(registry.NewItem("PlayStation 5"));
registry.Add(registry.NewItem("Nintendo Switch"));

registry.Load(db);

bool running = true;

while (running)
{
    Console.Clear();

    Console.BackgroundColor = ConsoleColor.Black;

    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.WriteLine("╔══════════════════════════════════════════════╗");

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("║          GAME CONSOLE REGISTRY 🎮           ║");

    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.WriteLine("╚══════════════════════════════════════════════╝");

    Console.ResetColor();

    Console.WriteLine();

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("1. View All Consoles");

    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.WriteLine("2. Search Consoles");

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("3. Visit a Console");

    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.WriteLine("4. Remove a Console");

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("5. View Sorted Consoles");

    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.WriteLine("6. Show Consoles With Games");

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("7. Save and Exit");

    Console.ResetColor();

    Console.WriteLine();
    Console.Write("Choice: ");

    string? choice = Console.ReadLine();

    Console.Clear();

    switch (choice)
    {
        case "1":

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("══════════════════════════════════════════════");
            Console.WriteLine("        ALL CONSOLES");
            Console.WriteLine("══════════════════════════════════════════════");
            Console.ResetColor();

            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"{"Console",-25} {"Visits",-10} {"Games"}");
            Console.ResetColor();

            foreach (GameConsole console in registry.All())
            {
                Console.WriteLine(
                    $"{console.Name,-25} {console.TimesVisited,-10} {console.Games.Count}");
            }

            break;

        case "2":

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write("Search: ");
            Console.ResetColor();

            string? term = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(term))
            {
                var found = registry.Matching(term);

                Console.WriteLine();

                if (found.Count == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("No matching consoles found.");
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;

                    foreach (var item in found)
                    {
                        Console.WriteLine(item.Name);
                    }

                    Console.ResetColor();
                }
            }

            break;

        case "3":

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write("Console name: ");
            Console.ResetColor();

            string? visitName = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(visitName))
            {
                GameConsole? console = registry.Find(visitName);

                if (console == null)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Console not found.");
                    Console.ResetColor();
                }
                else
                {
                    console.Visit();

                    Console.ForegroundColor = ConsoleColor.Green;

                    Console.WriteLine(
                        $"{console.Name} has now been visited {console.TimesVisited} time(s).");

                    Console.ResetColor();
                }
            }

            break;

        case "4":

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write("Remove console: ");
            Console.ResetColor();

            string? removeName = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(removeName))
            {
                if (registry.Remove(removeName))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Console removed.");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Console not found.");
                }

                Console.ResetColor();
            }

            break;

        case "5":

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("🌴 SORTED CONSOLES 🌴");
            Console.ResetColor();

            Console.WriteLine();

            foreach (var item in registry.Sorted())
            {
                Console.WriteLine(item.Name);
            }

            break;

        case "6":

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("🎮 CONSOLES WITH GAMES 🎮");
            Console.ResetColor();

            Console.WriteLine();

            foreach (string name in registry.WithDetails(db))
            {
                Console.WriteLine(name);
            }

            break;

        case "7":

            GameConsole? xbox = registry.Find("Xbox One");

            if (xbox != null &&
                !xbox.Games.Any(g => g.Name == "Halo Infinite"))
            {
                xbox.Games.Add(
                    registry.NewDetail("Halo Infinite"));
            }

            RegistryDesk.Import(registry);

            registry.Save(db);

            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Data saved successfully.");
            Console.WriteLine("Goodbye!");
            Console.ResetColor();

            running = false;
            continue;

        default:

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Invalid choice.");
            Console.ResetColor();

            break;
    }

    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("Press ENTER to continue...");
    Console.ResetColor();

    Console.ReadLine();
}