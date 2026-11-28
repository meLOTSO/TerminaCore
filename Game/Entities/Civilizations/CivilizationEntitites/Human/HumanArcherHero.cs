using Game.Entities.Abstract;
using Game.Entities.Civilizations.Abstract;
using Game.Entities.Civilizations.Enums;
using TerminaCore.Graphics;

namespace Game.Entities.Civilizations.CivilizationEntities.Human;

public class HumanArcherHero : ArcherHeroBase
{
    public override bool[,] StepAreaPart => Area.GetR2();
    public override bool[,] DamageAreaPart => Area.GetR6();

    public override int Damage { get; } = 4;
    public override int AttackPlus { get; } = 2;
    public override string Name { get; } = "Арбалетчик";
    public override int Cost { get; } = 7;
    public override int Health { get; protected set; } = 12;
    public override int Armor { get; } = 11;

    public HumanArcherHero()
    {
        SetColors(ConsoleColor.Blue, ConsoleColor.DarkBlue);
    }
}