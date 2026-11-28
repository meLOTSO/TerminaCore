using Game.Entities.Abstract;
using Game.Entities.Civilizations.Abstract;
using Game.Entities.Civilizations.Enums;
using TerminaCore.Graphics;

namespace Game.Entities.Civilizations.CivilizationEntities.Human;

public class HumanBankTower : BankTowerBase
{
    public override int SummarizeValue { get; } = 2;
    public override string Name { get; } = "Казначейство";
    public override int Cost { get; } = 9;
    public override int Health { get; protected set; } = 30;
    public override int Armor { get; } = 12;

    public HumanBankTower(BankCore bankCore) : base(bankCore)
    {
        SetColors(ConsoleColor.Blue, ConsoleColor.DarkBlue);
    }
}