using Game.Entities.Civilizations.Abstract;
using Game.Entities.Civilizations.CivilizationModels;
using Game.Entities.Civilizations.Enums;

namespace Game.Entities.Civilizations;

public class CivilizationsInterfaceBuilder
{
    protected List<CivilizationDescriptor> CivilizationModelCreators = [];

    public void AddCivilization(string name, Func<CivilizationModelBase> civilizationModelCreator, ConsoleColor? color)
    {
        CivilizationModelCreators.Add(new CivilizationDescriptor(name, civilizationModelCreator, color));
    }

    public CivilizationsInterface Build()
    {
        int len = Enum.GetValues<CivilizationType>().Length;
        bool[] added = new bool[len];
        List<CivilizationBag> civilizationModels = [];
        CivilizationModelBase civilizationModel;
        int civTypeIndex;
        foreach (var creator in CivilizationModelCreators)
        {
            civilizationModel = creator.CivilizationCreator.Invoke();
            civTypeIndex = (int)civilizationModel.CivilizationType;
            if (!added[civTypeIndex])
            {
                civilizationModels.Add(new CivilizationBag(creator.Name, civilizationModel, creator.Color));
                added[civTypeIndex] = true;
            }
        }
        return new CivilizationsInterface(civilizationModels);
    }
}

