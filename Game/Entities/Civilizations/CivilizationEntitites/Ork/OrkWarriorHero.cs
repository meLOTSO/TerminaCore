using Game.Entities.Abstract;
using Game.Entities.Civilizations.Abstract;
using Game.Entities.Civilizations.Enums;

namespace Game.Entities.Civilizations.CivilizationEntities.Ork;

public class OrkWarriorHero : WarriorHeroBase
{
    public override bool[,] StepAreaPart => Area.GetR2();
    public override bool[,] DamageAreaPart => Area.GetR2();

    public override int Damage { get; } = 7;
    public override int AttackPlus { get; } = 1;
    public override string Name { get; } = "Орк-громила";
    public override int Cost { get; } = 7;
    public override int Health { get; protected set; } = 26;
    public override int Armor { get; } = 10;

    public OrkWarriorHero()
    {
        SetColors(ConsoleColor.DarkBlue, ConsoleColor.Green);
    }
}