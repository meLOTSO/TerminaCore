using Game.Entities.Abstract;
using Game.Entities.Civilizations.Abstract;
using Game.Entities.Civilizations.Enums;

namespace Game.Entities.Civilizations.CivilizationEntities.Vampyr;

public class VampyrArcherHero : ArcherHeroBase
{
    public override bool[,] StepAreaPart => Area.GetR3();
    public override bool[,] DamageAreaPart => Area.GetR5();

    public override int Damage { get; } = 5;
    public override int AttackPlus { get; } = 4;
    public override string Name { get; } = "Теневой маг";
    public override int Cost { get; } = 10;
    public override int Health { get; protected set; } = 9;
    public override int Armor { get; } = 13;

    public VampyrArcherHero()
    {
        SetColors(ConsoleColor.Red, ConsoleColor.DarkRed);
    }
}