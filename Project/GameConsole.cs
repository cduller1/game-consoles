using System;
using System.Collections.Generic;

public class GameConsole : IListed
{
    public int Id { get; set; }

    public string Name { get; private set; }

    public int TimesVisited { get; private set; }

    public List<Game> Games { get; private set; } = new List<Game>();

    public GameConsole(string name)
    {
        Name = name;
        TimesVisited = 0;
    }

    public void Visit()
    {
        TimesVisited++;
    }

    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException(nameof(newName));

        Name = newName;
    }

    public string Kind => "GAMECONSOLE";

    public string Line() =>
        $"{Name} - visited {TimesVisited}x";
}