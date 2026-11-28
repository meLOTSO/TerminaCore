using Game.Entities.Abstract;
using Game.Entities.Civilizations.Abstract;
using Game.Entities.Civilizations.Enums;

namespace Game.Entities.Civilizations.CivilizationEntities.Ork;

public class OrkBankTower : BankTowerBase
{
    public override int SummarizeValue { get; } = 2;
    public override int Cost { get; } = 6;
    public override string Name { get; } = "Лагерь налетчиков";
    public override int Health { get; protected set; } = 45;
    public override int Armor { get; } = 10;

    public OrkBankTower(BankCore bankCore) : base(bankCore)
    {
        SetColors(ConsoleColor.DarkGreen, ConsoleColor.Green);
    }
}