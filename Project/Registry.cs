using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

public class Registry : IListed
{
    private readonly List<GameConsole> _items = new List<GameConsole>();

    public static string Topic => "This project is about managing a collection of game consoles.";

    public GameConsole NewItem(string name) => new GameConsole(name);

    public Game NewDetail(string name) => new Game(name);

    public void Add(GameConsole item)
    {
        if (Find(item.Name) != null)
            return;

        _items.Add(item);
    }

    public int Count => _items.Count;

    public List<GameConsole> All()
    {
        return new List<GameConsole>(_items);
    }

    public GameConsole? Find(string name)
    {
        return _items.FirstOrDefault(i => i.Name == name);
    }

    public bool Remove(string name)
    {
        var item = Find(name);

        if (item == null)
            return false;

        _items.Remove(item);
        return true;
    }

    public string Kind => "REGISTRY";

    public string Line() =>
        $"{Topic} - {Count} on file";

    public List<IListed> Everything()
    {
        var list = new List<IListed>();
        list.Add(this);

        foreach (var item in _items)
            list.Add(item);

        return list;
    }

    public List<GameConsole> Matching(string term)
    {
        return _items
            .Where(i => i.Name.Contains(term, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public List<string> Names()
    {
        return _items
            .Select(i => i.Name)
            .ToList();
    }

    public List<GameConsole> Sorted()
    {
        return _items
            .OrderBy(i => i.Name)
            .ToList();
    }

    public void Save(ProjectContext db)
    {
        foreach (GameConsole item in _items)
        {
            if (item.Id == 0)
            {
                db.GameConsoles.Add(item);
            }
            else
            {
                db.GameConsoles.Update(item);
            }
        }

        foreach (GameConsole row in db.GameConsoles.ToList())
        {
            if (!_items.Any(item => item.Id == row.Id))
            {
                db.GameConsoles.Remove(row);
            }
        }

        db.SaveChanges();
    }

    public void Load(ProjectContext db)
    {
        List<GameConsole> loaded = db.GameConsoles
            .Include(item => item.Games)
            .OrderBy(item => item.Id)
            .ToList();

        if (loaded.Count == 0)
        {
            return;
        }

        _items.Clear();

        _items.AddRange(loaded);
    }

    public List<string> WithDetails(ProjectContext db)
    {
        return db.GameConsoles
            .Where(item => item.Games.Any())
            .OrderBy(item => item.Name)
            .Select(item => item.Name)
            .ToList();
    }

    public int Import(string path)
    {
        string json = File.ReadAllText(path);

        List<string> names =
            JsonSerializer.Deserialize<List<string>>(json)
            ?? new List<string>();

        foreach (string name in names)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new InvalidDataException(
                    "The file has a blank name in it.");
            }
        }

        int before = Count;

        foreach (string name in names)
        {
            Add(NewItem(name));
        }

        return Count - before;
    }
}