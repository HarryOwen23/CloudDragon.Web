using Xunit;
using CloudDragon.Domain.Entities;
using System;
using Moq;

public class CharacterTests
{
    [Fact]
    public void Create_Sets_Properties()
    {
        var character = Character.Create("Test", "Elf", "Wizard", 3, 15, 12);
        Assert.Equal("Test", character.Name);
        Assert.Equal("Elf", character.Race);
        Assert.Equal("Wizard", character.Class);
        Assert.Equal(3, character.Level);
        Assert.Equal(15, character.HP);
        Assert.Equal(12, character.AC);
    }
}