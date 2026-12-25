using Game.Entities.Abstract;
using Game.Entities.Civilizations.Abstract;
using Game.Entities.Civilizations.Enums;
using TerminaCore.Graphics;

namespace Game.Entities.Civilizations.CivilizationEntities.Human;

public class HumanBankTower : BankTowerBase
{
    public override int SummarizeValue { get; } = 3;
    public override string Name { get; } = "Казначейство";
    public override int Cost { get; } = 8;
    public override int Health { get; protected set; } = 13;
    public override int Armor { get; } = 11;

    public HumanBankTower(BankCore bankCore) : base(bankCore)
    {
        SetColors(ConsoleColor.Blue, ConsoleColor.DarkBlue);
    }
}