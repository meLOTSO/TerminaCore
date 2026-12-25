using Game.Entities.Abstract;
using Game.Entities.Civilizations.Abstract;
using Game.Entities.Civilizations.Enums;
using TerminaCore.Graphics;

namespace Game.Entities.Civilizations.CivilizationEntities.Elf;

public class ElfBankTower : BankTowerBase
{
    public override string Name { get; } = "Древо жизни";
    public override int SummarizeValue { get; } = 4;
    public override int Cost { get; } = 12;
    public override int Health { get; protected set; } = 11;
    public override int Armor { get; } = 10;

    public ElfBankTower(BankCore bankCore) : base(bankCore)
    {
        SetColors(ConsoleColor.Magenta, ConsoleColor.DarkMagenta);
    }
}