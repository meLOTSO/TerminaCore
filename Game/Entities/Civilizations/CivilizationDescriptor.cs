using Game.Entities.Civilizations.Abstract;

namespace Game.Entities.Civilizations;

public record class CivilizationDescriptor(string Name, Func<CivilizationModelBase> CivilizationCreator, ConsoleColor? Color);