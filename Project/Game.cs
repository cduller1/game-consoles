public class Game
{
    public int Id { get; set; }

    public int GameConsoleId { get; set; }

    public string Name { get; private set; }

    public Game(string name)
    {
        Name = name;
    }
}