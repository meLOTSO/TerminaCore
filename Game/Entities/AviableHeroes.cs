using Game.Entities.Abstract;
using Game.Entities.Civilizations;

public class AviableHeroes
{
    private CivilizationsInterface _civilizationInterface = null!;
    private Dictionary<HeroBase, bool> _heroes = []; // hero: isStepped

    public event Action<HeroBase>? OnAdd;
    public event Action<HeroBase>? OnRemove;

    public IReadOnlyDictionary<HeroBase, bool> Heroes => _heroes;

    public AviableHeroes()
    {
    }

    public AviableHeroes(CivilizationsInterface civilizationsInterface)
    {
        _civilizationInterface = civilizationsInterface;
        _heroes = _civilizationInterface.ActiveCivilization.CivilizationModel.Heroes.ToDictionary(hero => hero, _ => false);

        _civilizationInterface.OnCivilizationChange += value =>
        {
            _heroes = value.New.CivilizationModel.Heroes.ToDictionary(hero => hero, _ => false);
        };
    }

    public void Add(HeroBase hero)
    {
        _heroes[hero] = false;
        OnAdd?.Invoke(hero);
    }

    public bool Remove(HeroBase hero)
    {
        bool removed = _heroes.Remove(hero);
        if (removed)
            OnRemove?.Invoke(hero);
        return removed;
    }

    public bool IsWalked(HeroBase hero)
    {
        return _heroes.TryGetValue(hero, out bool stepped) ? stepped : false;
    }

    public bool Walked(HeroBase hero)
    {
        if (!_heroes.ContainsKey(hero))
            return false;

        _heroes[hero] = true;
        return true;
    }
}