using System.Net.WebSockets;
using Game.Entities.Abstract;
using Game.Entities.Civilizations.Enums;

namespace Game.Entities.Civilizations.Abstract;

public abstract class CivilizationModelBase
{
    private readonly ICivilizationFactory _civilizationFactory;
    private readonly List<HeroBase> _heroes = [];
    private readonly List<TowerBase> _towers = [];
    private readonly Dictionary<HeroType, HeroBase> _heroesInfo = new();
    private readonly Dictionary<TowerType, TowerBase> _towersInfo = new();

    public event Action<CivilizationModelBase, KingHeroBase>? OnKingDie;
    public event Action<CivilizationModelBase, EntityBase>? OnEntityDie;

    public KingHeroBase King { get; init; }
    public IReadOnlyList<HeroBase> Heroes => _heroes;
    public IReadOnlyList<TowerBase> Towers => _towers;
    public CivilizationType CivilizationType { get; }
    public BankCore BankCore { get; set; } = new BankCore();

    public CivilizationModelBase(CivilizationType civilizationType, ICivilizationFactory civilizationFactory)
    {
        this.CivilizationType = civilizationType;
        _civilizationFactory = civilizationFactory;

        King = _civilizationFactory.CreateKingHero();
        King.OnDie += OnEntityDieTargetInvoke;
        King.OnDie += OnKingDieTargetInvoke;
        _heroes.Add(King);

        this.OnEntityDie += OnEntityDieHandler;
    }

    public virtual HeroBase AddHero(HeroType heroType)
    {
        if (heroType == HeroType.King) return King;

        HeroBase hero = heroType switch
        {
            HeroType.Warrior => _civilizationFactory.CreateWarriorHero(),
            HeroType.Archer => _civilizationFactory.CreateArcherHero(),
            _ => throw new ArgumentException($"Тип персонажа '{heroType}' не зарегистрирован.")
        };

        hero.OnDie += OnEntityDieTargetInvoke;
        _heroes.Add(hero);
        return hero;
    }

    public virtual HeroBase GetHero(HeroType heroType)
    {
        if (_heroesInfo.TryGetValue(heroType, out HeroBase? hero))
        {
            return hero;
        }
        hero = heroType switch
        {
            HeroType.King => _civilizationFactory.CreateKingHero(),
            HeroType.Warrior => _civilizationFactory.CreateWarriorHero(),
            HeroType.Archer => _civilizationFactory.CreateArcherHero(),
            _ => throw new ArgumentException($"Тип персонажа '{heroType}' не зарегистрирован.")
        };
        _heroesInfo[heroType] = hero;
        return hero;
    }

    public HeroBase? RemoveFirstHero(Predicate<HeroBase> predicate)
    {
        for (int i = 0; i < _heroes.Count; i++)
        {
            if (predicate.Invoke(_heroes[i]))
            {
                var hero = _heroes[i];
                hero.OnDie -= OnEntityDieTargetInvoke;
                _heroes.RemoveAt(i);
                return hero;
            }
        }
        return null;
    }

    public virtual TowerBase AddTower(TowerType towerType)
    {
        TowerBase towerBase = towerType switch
        {
            TowerType.Bank => _civilizationFactory.CreateBankTower(BankCore),
            _ => throw new ArgumentException($"Тип здания '{towerType}' не зарегистрирован.")
        };

        towerBase.OnDie += OnEntityDieTargetInvoke;
        _towers.Add(towerBase);
        return towerBase;
    }

    public virtual TowerBase GetTower(TowerType towerType)
    {
        if (_towersInfo.TryGetValue(towerType, out TowerBase? tower))
        {
            return tower;
        }
        tower = towerType switch
        {
            TowerType.Bank => _civilizationFactory.CreateBankTower(BankCore),
            _ => throw new ArgumentException($"Тип здания '{towerType}' не зарегистрирован.")
        };
        _towersInfo[towerType] = tower;
        return tower;
    }

    public TowerBase? RemoveFirstTower(Predicate<TowerBase> predicate)
    {
        for (int i = 0; i < _towers.Count; i++)
        {
            if (predicate.Invoke(_towers[i]))
            {
                var tower = _towers[i];
                tower.OnDie -= OnEntityDieTargetInvoke;
                _towers.RemoveAt(i);
                return tower;
            }
        }
        return null;
    }

    public EntityBase? RemoveFirstEntity(Predicate<EntityBase> predicate)
    {
        return (EntityBase?)RemoveFirstHero(h => predicate(h))
            ?? RemoveFirstTower(t => predicate(t));
    }

    public IEnumerable<HeroBase> HeroesWhere(Predicate<HeroBase> predicate)
    {
        foreach (var hero in Heroes)
            if (predicate.Invoke(hero))
                yield return hero;
    }

    public HeroBase? HeroesFirst(Predicate<HeroBase> predicate)
    {
        foreach (var hero in Heroes)
            if (predicate.Invoke(hero))
                return hero;
        return null;
    }

    public IEnumerable<TowerBase> TowersWhere(Predicate<TowerBase> predicate)
    {
        foreach (var tower in Towers)
            if (predicate.Invoke(tower))
                yield return tower;
    }

    public TowerBase? TowersFirst(Predicate<TowerBase> predicate)
    {
        foreach (var tower in Towers)
            if (predicate.Invoke(tower))
                return tower;
        return null;
    }

    public IEnumerable<EntityBase> EntitiesWhere(Predicate<EntityBase> predicate)
    {
        foreach (var hero in Heroes)
            if (predicate.Invoke(hero))
                yield return hero;

        foreach (var tower in Towers)
            if (predicate.Invoke(tower))
                yield return tower;
    }

    private void OnEntityDieTargetInvoke(EntityBase entity)
    {
        OnEntityDie?.Invoke(this, entity);
    }

    private void OnKingDieTargetInvoke(EntityBase entity)
    {
        King.OnDie -= OnKingDieTargetInvoke;
        OnKingDie?.Invoke(this, King);
    }

    private void OnEntityDieHandler(CivilizationModelBase civilizationModel, EntityBase entity)
    {
        RemoveFirstEntity(e => e.Id == entity.Id);
    }

    public void ClearEntities()
    {
        _heroes.Clear();
        _towers.Clear();
    }
}