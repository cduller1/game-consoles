using System;
using Microsoft.EntityFrameworkCore;
using Xunit;
using System.IO;
using System.Linq;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Project.Migrations;

public class RegistryTests
{
    [Fact]
    public void Check1_WeeksFourToSevenStillHold()
    {
        var registry = new Registry();
        registry.Add(registry.NewItem("A"));
        registry.Add(registry.NewItem("B"));

        Assert.Equal(2, registry.Count);
    }

    [Fact]
    public void Check2_TheRegistryWritesItselfDown()
    {
        DbContextOptions<ProjectContext> options = new DbContextOptionsBuilder<ProjectContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var registry = new Registry();
        registry.Add(registry.NewItem("A"));

        registry.Save(new ProjectContext(options));

        Assert.Equal(1, new ProjectContext(options).GameConsoles.CountAsync().Result);
    }

    [Fact]
    public void Check3_TheRegistrySurvivesARestart()
    {
        DbContextOptions<ProjectContext> options = new DbContextOptionsBuilder<ProjectContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var registry = new Registry();
        registry.Add(registry.NewItem("A"));

        registry.Save(new ProjectContext(options));

        var reopened = new Registry();
        reopened.Load(new ProjectContext(options));

        Assert.Equal(1, reopened.Count);
        Assert.Equal("A", reopened.All()[0].Name);
    }

    [Fact]
    public void Check4_ARecordKeepsItsOwnFacts()
    {
        DbContextOptions<ProjectContext> options = new DbContextOptionsBuilder<ProjectContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var registry = new Registry();
        var item = registry.NewItem("A");

        registry.Add(item);

        item.Visit();

        registry.Save(new ProjectContext(options));

        var reopened = new Registry();
        reopened.Load(new ProjectContext(options));

        Assert.Equal(1, reopened.Count);
        Assert.Equal(1, reopened.All()[0].TimesVisited);
    }

    [Fact]
    public void Week8_TheRegistrySurvivesARestart()
    {
        DbContextOptions<ProjectContext> options = new DbContextOptionsBuilder<ProjectContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var registry = new Registry();
        var item = registry.NewItem("Console");

        registry.Add(item);

        item.Visit();

        registry.Save(new ProjectContext(options));

        var reopened = new Registry();
        reopened.Load(new ProjectContext(options));

        Assert.Equal(1, reopened.Count);
        Assert.Equal(1, reopened.All()[0].TimesVisited);
    }

    [Fact]
    public void Week9_FindComesBackEmptyHanded()
    {
        var registry = new Registry();
        var item = registry.NewItem("TestConsole");

        registry.Add(item);

        Assert.Same(item, registry.Find("TestConsole"));
        Assert.Null(registry.Find("NoSuchName"));
    }

    [Fact]
    public void Week10_ASecondSaveChangesTheRow()
    {
        DbContextOptions<ProjectContext> options = new DbContextOptionsBuilder<ProjectContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        Registry registry = new Registry();
        registry.Add(registry.NewItem("Xbox"));
        registry.Save(new ProjectContext(options));

        ProjectContext db = new ProjectContext(options);

        Registry nextRun = new Registry();
        nextRun.Load(db);

        GameConsole item = nextRun.Find("Xbox")!;
        item.Visit();

        nextRun.Save(db);

        Registry reopened = new Registry();
        reopened.Load(new ProjectContext(options));

        Assert.Equal(1, reopened.Count);
        Assert.Equal(1, reopened.Find("Xbox")!.TimesVisited);
    }

    [Fact]
    public void Week11_ARemovedRecordStaysGone()
    {
        DbContextOptions<ProjectContext> options = new DbContextOptionsBuilder<ProjectContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        Registry registry = new Registry();

        GameConsole kept = registry.NewItem("Xbox");
        GameConsole removed = registry.NewItem("PlayStation");

        registry.Add(kept);
        registry.Add(removed);

        registry.Save(new ProjectContext(options));

        ProjectContext db = new ProjectContext(options);

        Registry nextRun = new Registry();
        nextRun.Load(db);

        nextRun.Remove("PlayStation");

        nextRun.Save(db);

        Registry reopened = new Registry();
        reopened.Load(new ProjectContext(options));

        Assert.Equal(1, reopened.Count);
        Assert.Null(reopened.Find("PlayStation"));
    }

[Fact]
public void Week12_DetailsComeBack()
{
    DbContextOptions<ProjectContext> options = new DbContextOptionsBuilder<ProjectContext>()
        .UseInMemoryDatabase(Guid.NewGuid().ToString())
        .Options;

    Registry registry = new Registry();

    GameConsole console = registry.NewItem("Xbox");

    console.Games.Add(registry.NewDetail("Halo Infinite"));
    console.Games.Add(registry.NewDetail("Forza Horizon"));

    registry.Add(console);

    registry.Save(new ProjectContext(options));

    Registry reopened = new Registry();
    reopened.Load(new ProjectContext(options));

    Assert.Equal(2, reopened.Find("Xbox")!.Games.Count);
    }

[Fact]
public void Week13_ABadFileAddsNothing()
{
    string path = Path.Combine(
        Path.GetTempPath(),
        Guid.NewGuid() + ".json");

    File.WriteAllText(
        path,
        """[ "Xbox", "" ]""");

    Registry registry = new Registry();

    Assert.Throws<InvalidDataException>(
        () => registry.Import(path));

    Assert.Equal(0, registry.Count);
}

[Fact]
public void Week14_TheOldRecordsGetThreeStars()
{
    Migration migration = new EveryRecordGetsStars();

    AddColumnOperation stars = migration.UpOperations
        .OfType<AddColumnOperation>()
        .Single(op => op.Name == "Stars");

    Assert.Equal(3, stars.DefaultValue);
}
}