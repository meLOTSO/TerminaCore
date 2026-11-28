using Game.Entities.Abstract;
using Game.Entities.Civilizations.Abstract;
using Game.Entities.Civilizations.Enums;
using TerminaCore.Graphics;

namespace Game.Entities.Civilizations.CivilizationEntities.Human;

public class HumanKingHero : KingHeroBase
{
    public override bool[,] StepAreaPart => Area.GetR3();
    public override bool[,] DamageAreaPart => Area.GetR2();

    public override int Damage { get; } = 4;
    public override int AttackPlus { get; } = 2;
    public override string Name { get; } = "Верховный Король";
    public override int SummarizeValue { get; } = 2;
    // public override int Health { get; protected set; } = 40;
    public override int Health { get; protected set; } = 1;
    public override int Armor { get; } = 14;

    public HumanKingHero()
    {
        SetColors(ConsoleColor.Blue, ConsoleColor.DarkBlue);
    }
}