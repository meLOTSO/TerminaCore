using Game.Entities.Abstract;
using Game.Entities.Civilizations.Abstract;
using Game.Entities.Civilizations.Enums;

namespace Game.Entities.Civilizations.CivilizationEntities.Ork;

public class OrkKingHero : KingHeroBase
{
    public override bool[,] StepAreaPart => Area.GetR2();
    public override bool[,] DamageAreaPart => Area.GetR2();

    public override int SummarizeValue { get; } = 1;
    public override int Damage { get; } = 8;
    public override int AttackPlus { get; } = -2;
    public override string Name { get; } = "Вождь Орды";
    public override int Health { get; protected set; } = 80;
    public override int Armor { get; } = 16;

    public OrkKingHero()
    {
        SetColors(ConsoleColor.DarkGreen, ConsoleColor.Green);
    }
}