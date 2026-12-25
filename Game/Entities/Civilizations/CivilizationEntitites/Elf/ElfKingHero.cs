using Game.Entities.Abstract;
using Game.Entities.Civilizations.Abstract;
using Game.Entities.Civilizations.Enums;
using TerminaCore.Graphics;

namespace Game.Entities.Civilizations.CivilizationEntities.Elf;

public class ElfKingHero : KingHeroBase
{
    public override bool[,] StepAreaPart => new bool[,]
    {
        {false, true, true, true},
        {true, true, true, true}
    };

    public override bool[,] DamageAreaPart => new bool[,]
    {
        {false, true, true},
        {true, true, true},
    };

    public override int Damage { get; } = 4;
    public override int AttackPlus { get; } = 2;
    public override string Name { get; } = "Владыка леса";
    public override int SummarizeValue { get; } = 3;
    public override int Health { get; protected set; } = 34;
    public override int Armor { get; } = 13;

    public ElfKingHero()
    {
        SetColors(ConsoleColor.Magenta, ConsoleColor.DarkMagenta);
    }
}