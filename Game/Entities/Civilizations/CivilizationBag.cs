using Game.Entities.Civilizations.Abstract;

namespace Game.Entities.Civilizations;

public record struct CivilizationBag(string CivilizationName, CivilizationModelBase CivilizationModel, ConsoleColor? CivilizationColor);