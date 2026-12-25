using Game.Entities.Abstract;
using Game.Entities.Civilizations.Abstract;
using Game.Entities.Civilizations.Enums;
using TerminaCore.Graphics;

namespace Game.Entities.Civilizations.CivilizationEntities.Elf;

public class ElfArcherHero : ArcherHeroBase
{
    public override bool[,] StepAreaPart => new bool[,]
    {
        {false, true, true, true},
        {true, true, true, true},
    };

    public override bool[,] DamageAreaPart => new bool[,]
    {
        {false, false, false, false, true, true, true},
        {false, false, false, true, true, true, true},
        {false, false, true, true, true, true, true},
        {false, true, true, true, true, true, true},
        {true, true, true, true, true, true, true},
    };

    public override int Damage { get; } = 5;
    public override int AttackPlus { get; } = 3;
    public override string Name { get; } = "Лесной рейнджер";
    public override int Health { get; protected set; } = 8;
    public override int Armor { get; } = 10;
    public override int Cost { get; } = 9;

    public ElfArcherHero()
    {
        SetColors(ConsoleColor.Magenta, ConsoleColor.DarkMagenta);
    }
}