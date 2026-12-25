using Game.Entities.Abstract;
using Game.Entities.Civilizations.Abstract;
using Game.Entities.Civilizations.Enums;

namespace Game.Entities.Civilizations.CivilizationEntities.Vampyr;

public class VampyrWarriorHero : WarriorHeroBase
{
    public override bool[,] StepAreaPart => Area.GetR4();
    public override bool[,] DamageAreaPart => Area.GetR2();

    public override int Damage { get; } = 4;
    public override int AttackPlus { get; } = 3;
    public override string Name { get; } = "Вампир-страж";
    public override int Cost { get; } = 8;
    public override int Health { get; protected set; } = 12;
    public override int Armor { get; } = 15;

    public VampyrWarriorHero()
    {
        SetColors(ConsoleColor.Red, ConsoleColor.DarkRed);
    }
}