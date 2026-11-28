using Game.Entities.Civilizations;

public class CivilizationWinInfo
{
    public CivilizationBag CivilizationBag { get; set; }

    public CivilizationWinInfo()
    {
    }

    public CivilizationWinInfo(CivilizationBag civilizationBag)
    {
        CivilizationBag = civilizationBag;
    }
}