using Game.Entities.Civilizations.Abstract;
using Game.Entities.Civilizations.CivilizationModels;
using Game.Entities.Civilizations.Enums;

namespace Game.Entities.Civilizations.Factories;

public static class CivilizationModelsFactory
{
    public static CivilizationModelBase CreateModel(CivilizationType civilizationType) => civilizationType switch
    {
        CivilizationType.Human => new HumanCivilizationModel(),
        CivilizationType.Elf => new ElfCivilizationModel(),
        CivilizationType.Ork => new OrkCivilizationModel(),
        CivilizationType.Vampyr => new VampyrCivilizationModel(),
        _ => throw new ArgumentException($"Тип {civilizationType.GetType().Name} не зарегистрирован.")
    };
}