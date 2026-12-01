using System;
using System.Collections.Generic;

public class GameConsole : IListed
{
    public int Id { get; set; }

    public string Name { get; private set; }

    public int TimesVisited { get; private set; }

    public List<Game> Games { get; private set; } = new List<Game>();

    public DateTime? Added { get; private set; }

    public int Stars { get; set; } = 3;

    public GameConsole(string name)
    {
        Name = name;
        TimesVisited = 0;
        Added = DateTime.Now;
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

    public string AddedOn()
    {
        if (Added == null)
        {
            return "-";
        }

        return Added.Value.ToString("yyyy-MM-dd");
    }

    public string Kind => "GAMECONSOLE";

    public string Line() =>
        $"{Name} - visited {TimesVisited}x - added {AddedOn()}, {Stars} stars";
}