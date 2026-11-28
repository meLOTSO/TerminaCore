using Game.Entities.Abstract;
using Game.Entities.Civilizations.Abstract;
using Game.Entities.Civilizations.Enums;
using TerminaCore.Graphics;

namespace Game.Entities.Civilizations.CivilizationEntities.Human;

public class HumanWarriorHero : WarriorHeroBase
{
    public override bool[,] StepAreaPart => Area.GetR3();
    public override bool[,] DamageAreaPart => Area.GetR2();

    public override int Damage { get; } = 3;
    public override int AttackPlus { get; } = 2;
    public override string Name { get; } = "Латник";
    public override int Cost { get; } = 5;
    public override int Health { get; protected set; } = 18;
    public override int Armor { get; } = 13;

    public HumanWarriorHero()
    {
        SetColors(ConsoleColor.Blue, ConsoleColor.DarkBlue);
    }
}