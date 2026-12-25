using Game.Entities.Abstract;
using Game.Entities.Civilizations.Abstract;

namespace Game.Entities.Civilizations;

public class CivilizationsInterface
{
    private int _activeCivilizationIndex = 0;
    private List<CivilizationBag> _civilizationBags = [];

    public event Action<CivilizationModelBase, KingHeroBase>? OnKingDie;
    public event Action<CivilizationModelBase, EntityBase>? OnEntityDie;
    public event Action<(CivilizationBag Prev, CivilizationBag New)>? OnCivilizationChange;

    public IReadOnlyList<CivilizationBag> CivilizationBags => _civilizationBags;
    public CivilizationBag ActiveCivilization { get; protected set; }

    public CivilizationsInterface()
    {
    }

    public CivilizationsInterface(List<CivilizationBag> civilizationModels)
    {
        if (civilizationModels.Count < 1)
            throw new ArgumentException("Число цивилизаций должно быть не меньше единицы.");

        _civilizationBags = new List<CivilizationBag>(civilizationModels);
        this.ActiveCivilization = _civilizationBags[_activeCivilizationIndex];

        foreach (var civilizationModel in _civilizationBags)
        {
            civilizationModel.CivilizationModel.OnKingDie += OnKingTargetInvoke;
            civilizationModel.CivilizationModel.OnEntityDie += OnEntityDieTargetInvoke;
        }
        OnKingDie += OnKingDieHandler;
    }

    public CivilizationBag NextCivilization()
    {
        var prev = _activeCivilizationIndex;
        _activeCivilizationIndex = (_activeCivilizationIndex + 1) % _civilizationBags.Count;
        ActiveCivilization = _civilizationBags[_activeCivilizationIndex];
        OnCivilizationChange?.Invoke((_civilizationBags[prev], _civilizationBags[_activeCivilizationIndex]));
        return ActiveCivilization;
    }

    public CivilizationBag PrevCivilization()
    {
        var prev = _activeCivilizationIndex;
        _activeCivilizationIndex = _activeCivilizationIndex == 0 ? _civilizationBags.Count - 1 : _activeCivilizationIndex - 1;
        ActiveCivilization = _civilizationBags[_activeCivilizationIndex];
        OnCivilizationChange?.Invoke((_civilizationBags[prev], _civilizationBags[_activeCivilizationIndex]));
        return ActiveCivilization;
    }

    private void OnKingTargetInvoke(CivilizationModelBase civilizationModel, KingHeroBase kingHero)
    {
        OnKingDie?.Invoke(civilizationModel, kingHero);
    }

    private void OnEntityDieTargetInvoke(CivilizationModelBase civilizationModel, EntityBase entity)
    {
        OnEntityDie?.Invoke(civilizationModel, entity);
    }

    private void OnKingDieHandler(CivilizationModelBase civilizationModel, KingHeroBase kingHero)
    {
        for (int i = 0; i < _civilizationBags.Count; i++)
        {
            if (_civilizationBags[i].CivilizationModel == civilizationModel)
            {
                _civilizationBags.RemoveAt(i);
                if (i <= _activeCivilizationIndex)
                    _activeCivilizationIndex = Math.Max(0, _activeCivilizationIndex - 1);
                break;
            }
        }
        civilizationModel.OnKingDie -= OnKingTargetInvoke;
    }
}