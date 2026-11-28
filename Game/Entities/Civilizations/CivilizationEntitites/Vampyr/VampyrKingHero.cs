using Game.Entities.Abstract;
using Game.Entities.Civilizations.Abstract;
using Game.Entities.Civilizations.Enums;

namespace Game.Entities.Civilizations.CivilizationEntities.Vampyr;

public class VampyrKingHero : KingHeroBase
{
    public override bool[,] StepAreaPart => Area.GetR4();
    public override bool[,] DamageAreaPart => Area.GetR2();

    public override int SummarizeValue { get; } = 1;
    public override int Damage { get; } = 3;
    public override int AttackPlus { get; } = 4;
    public override string Name { get; } = "Лорд Ночи";
    public override int Health { get; protected set; } = 30;
    public override int Armor { get; } = 17;

    public VampyrKingHero()
    {
        SetColors(ConsoleColor.Red, ConsoleColor.DarkRed);
    }
}