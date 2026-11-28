using Game.Entities.Abstract;
using Game.Entities.Civilizations.Abstract;
using Game.Entities.Civilizations.Enums;

namespace Game.Entities.Civilizations.CivilizationEntities.Ork;

public class OrkArcherHero : ArcherHeroBase
{
    public override bool[,] StepAreaPart => Area.GetR2();
    public override bool[,] DamageAreaPart => Area.GetR4();

    public override int Damage { get; } = 6;
    public override int AttackPlus { get; } = -1;
    public override string Name { get; } = "Метатель топоров";
    public override int Cost { get; } = 6;
    public override int Health { get; protected set; } = 20;
    public override int Armor { get; } = 10;

    public OrkArcherHero()
    {
        SetColors(ConsoleColor.DarkGreen, ConsoleColor.Green);
    }
}