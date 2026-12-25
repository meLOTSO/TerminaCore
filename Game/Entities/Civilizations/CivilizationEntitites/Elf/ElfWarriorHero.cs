using Game.Entities.Abstract;
using Game.Entities.Civilizations.Abstract;
using Game.Entities.Civilizations.Enums;
using TerminaCore.Graphics;

namespace Game.Entities.Civilizations.CivilizationEntities.Elf;

public class ElfWarriorHero : WarriorHeroBase
{
    public override bool[,] StepAreaPart => new bool[,]
    {
        {false, false, true, true, true},
        {false, true, true, true, true},
        {true, true, true, true, true},
    };

    public override bool[,] DamageAreaPart => new bool[,]
    {
        {false, true, true},
        {true, true, true},
    };

    public override int Damage { get; } = 4;
    public override int AttackPlus { get; } = 2;
    public override string Name { get; } = "Эльфийский танцор клинка";
    public override int Cost { get; } = 7;
    public override int Health { get; protected set; } = 12;
    public override int Armor { get; } = 14;

    public ElfWarriorHero()
    {
        SetColors(ConsoleColor.Magenta, ConsoleColor.DarkMagenta);
    }
}