using Game.Entities.Abstract;
using Game.Entities.Civilizations;
using Game.Entities.Civilizations.Enums;

public class ActiveHero
{
    public HeroBase? Hero { get; }
    public CivilizationBag HeroCivilizationBag { get; }

    public EntityBase? Enemy { get; }
    public CivilizationBag EnemyCivilizationBag { get; }

    public ActiveHero()
    {
    }

    public ActiveHero(HeroBase hero, CivilizationBag heroCivilizationBag)
    {
        Hero = hero;
        HeroCivilizationBag = heroCivilizationBag;
    }

    public ActiveHero(HeroBase hero, CivilizationBag heroCivilizationBag, EntityBase enemy, CivilizationBag enemyCivilizationBag)
        : this(hero, heroCivilizationBag)
    {
        Enemy = enemy;
        EnemyCivilizationBag = enemyCivilizationBag;
    }
}