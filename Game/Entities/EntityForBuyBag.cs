using Game.Enums;

namespace Game.Entities;

public class EntityForBuyBag
{
    private SalesEntities _entityForBuy;

    public bool IsSaleable { get; private set; }

    public SalesEntities EntityForBuy
    {
        get => _entityForBuy;
        set
        {
            IsSaleable = true;
            _entityForBuy = value;
        }
    }

    public void Clear()
    {
        IsSaleable = false;
        _entityForBuy = SalesEntities.None;
    }
}