using Game.Display;
using Game.Display.Abstract;
using Game.Entities;
using Game.Entities.Abstract;
using Game.Entities.Civilizations;
using Game.Entities.Civilizations.Abstract;
using Game.Entities.Civilizations.Enums;
using Game.Enums;
using Game.Tools;
using Game.Tools.Abstract;
using TerminaCore.DOMCore;
using TerminaCore.DOMCore.Enums;
using TerminaCore.DOMCore.Style;
using TerminaCore.EntityCore;
using TerminaCore.TerminaApplicationCore.Abstract;
using TerminaCore.TerminaApplicationCore.Abstract.GameBasicFunctional;
using TerminaCore.TerminaApplicationCore.Contexts;
using TerminaCore.TerminaApplicationCore.Extensions;
using TerminaCore.Graphics;
using TerminaCore.Graphics.Style;

internal class CivilizationSelectValue
{
    private CivilizationDisplayValue _civilizationDisplayValue;

    public SalesEntities EntityType => _civilizationDisplayValue.EntityType;
    public Texture? BgTexture => _civilizationDisplayValue.BgTexture;

    public CivilizationSelectValue(CivilizationDisplayValue civilizationDisplayValue)
    {
        _civilizationDisplayValue = civilizationDisplayValue;
    }
}

internal class CivilizationDisplayValue
{
    public SalesEntities EntityType { get; set; }
    public Texture Icon { get; set; }
    public Texture Label { get; set; }
    public Texture Damage { get; set; }
    public Texture Health { get; set; }
    public Texture Armor { get; set; }
    public Texture Strong { get; set; }
    public Texture Bank { get; set; }
    public Texture Cost { get; set; }
    public Texture? BgTexture { get; set; }

    public CivilizationDisplayValue(SalesEntities entityType, Texture icon, Texture label, Texture damage, Texture health, Texture armor, Texture strong, Texture bank, Texture cost, Texture? bgTexture)
        => (EntityType, Icon, Label, Damage, Health, Armor, Strong, Bank, Cost, BgTexture) = (entityType, icon, label, damage, health, armor, strong, bank, cost, bgTexture);
}

public class CivilizationBuyEnvironment : TerminaEnvironmentBase, IControl, IDrawable, IOpenEnvironment, IExitEnvironment
{
    private const int GAP = 4;
    private const int LABEL_LENGTH = 28;
    private const string INVALID_INTENTION_TEXT = "Не хватает денег в банке.";
    private const string NO_SELECTED_ENTITY = "Не выбрана сущность для покупки.";
    private const ConsoleColor SELECT_ACTIVE_COLOR = ConsoleColor.DarkYellow;
    private const ConsoleColor SELECT_NONACTIVE_COLOR = ConsoleColor.DarkGray;

    private Entity<CivilizationsInterface> _civilizationInterfaceEntity = null!;
    private CivilizationBag _activeCivilizationBag;
    private ModelNode _buttonLabelsNode = null!;
    private ModelNode _window = null!;
    private Texture _windowTexture = null!;
    private Texture _backgroundTexture = null!;
    private SalesEntities _selectedEntity = SalesEntities.None;
    private Output _output = null!;
    private bool _showOutput = false;
    private Option<CivilizationSelectValue> _option = new("Entities");
    private CivilizationDisplayValue _windowHeaders = new(
        SalesEntities.None,
        new Texture("   "),
        new Texture("Entity".PadRight(LABEL_LENGTH)),
        new Texture("Урон"),
        new Texture("Жизни"),
        new Texture("Щит"),
        new Texture("Сила"),
        new Texture("Прибыль"),
        new Texture("Цена"),
        null
    );
    private List<CivilizationDisplayValue> _civilizationDisplayValues = [];

    private CivilizationDisplayValue GetEmptyCivDisplayValue(SalesEntities EntityType, char icon)
        => new CivilizationDisplayValue(
            EntityType,
            new Texture($"[{icon}]".PadRight(_windowHeaders.Icon.Width)),
            new Texture(LABEL_LENGTH, 1),
            new Texture(_windowHeaders.Damage.Width, 1),
            new Texture(_windowHeaders.Health.Width, 1),
            new Texture(_windowHeaders.Armor.Width, 1),
            new Texture(_windowHeaders.Strong.Width, 1),
            new Texture(_windowHeaders.Bank.Width, 1),
            new Texture(_windowHeaders.Cost.Width, 1),
            null);

    public CivilizationBuyEnvironment()
    {
        _civilizationDisplayValues.Add(GetEmptyCivDisplayValue(SalesEntities.Bank, '$'));
        _civilizationDisplayValues.Add(GetEmptyCivDisplayValue(SalesEntities.Warrior, '/'));
        _civilizationDisplayValues.Add(GetEmptyCivDisplayValue(SalesEntities.Archer, 'D'));

        _option.OnSelectActiveIn += OnSelectActiveInHandler;
        _option.OnSelectActiveOut += OnSelectActiveOutHandler;
        _option.MaxSelectedSelects = 1;
    }

    private int GetEntityCost(SalesEntities entityType) => entityType switch
    {
        SalesEntities.Bank => ((BankTowerBase)_activeCivilizationBag.CivilizationModel.GetTower(TowerType.Bank).Tag!).Cost,
        SalesEntities.Warrior => ((WarriorHeroBase)_activeCivilizationBag.CivilizationModel.GetHero(HeroType.Warrior).Tag!).Cost,
        SalesEntities.Archer => ((ArcherHeroBase)_activeCivilizationBag.CivilizationModel.GetHero(HeroType.Archer).Tag!).Cost,
        _ => 0
    };

    private void OnSelectActiveInHandler(ISelect<CivilizationSelectValue> select)
    {
        _selectedEntity = select.Value.EntityType;
        select.Value.BgTexture!.BackgroundColor = SELECT_ACTIVE_COLOR;

        if (_activeCivilizationBag.CivilizationModel is null) return;

        int cost = GetEntityCost(select.Value.EntityType);
        var bankCore = _activeCivilizationBag.CivilizationModel.BankCore;
        bankCore.CancelIntention();
        bankCore.IntentionToSummarize(-cost);
    }

    private void OnSelectActiveOutHandler(ISelect<CivilizationSelectValue> select)
    {
        select.Value.BgTexture!.BackgroundColor = SELECT_NONACTIVE_COLOR;
    }

    public void Draw(DrawContext context)
    {
        context.Draw(_backgroundTexture);
        _window.ForEachBFS(node => context.Draw(node.Texture));
        _buttonLabelsNode.ForEachBFS(node => context.Draw(node.Texture));
        _output.Draw(context);
    }

    public void OnKeyPress(ControlContext controlContext)
    {
        switch (controlContext.Key)
        {
            case ConsoleKey.UpArrow when !_showOutput: _option.TryPrev(); break;
            case ConsoleKey.DownArrow when !_showOutput: _option.TryNext(); break;
            case ConsoleKey.Enter when _showOutput:
                _output.Hide();
                _showOutput = false;
                break;
            case ConsoleKey.Enter when !_showOutput:
                SelectEntity();
                break;
            case ConsoleKey.E when !_showOutput:
                TerminaApplicationContext.SetState(GameState.CivilizationMenu);
                break;
        }
    }

    private void SelectEntity()
    {
        _option.TrySelectEnter();

        if (_selectedEntity == SalesEntities.None)
        {
            _output.Write(NO_SELECTED_ENTITY);
            _showOutput = true;
        }
        else if (!_activeCivilizationBag.CivilizationModel.BankCore.CanAfford())
        {
            _output.Write(INVALID_INTENTION_TEXT);
            _showOutput = true;
        }
        else
        {
            TerminaApplicationContext.Entities.GetEntity<EntityForBuyBag>().Value!.EntityForBuy = _selectedEntity;
            TerminaApplicationContext.SetState(GameState.CivilizationAddEntity);
        }
    }

    public override void Initialize(TerminaApplicationContext context)
    {
        base.Initialize(context);
        var canvas = context.GetCanvasRequired();

        _backgroundTexture = new Texture(canvas.Width, canvas.Height, ' ') { IgnoreSet = [] };
        _civilizationInterfaceEntity = context.Entities.GetEntity<CivilizationsInterface>();

        InitializeButtonLabelsNode(canvas);
        InitializeOption(canvas);
        InitializeOutput(canvas);
    }

    public void OnOpen()
    {
        _output.Hide();
        _showOutput = false;

        _activeCivilizationBag = _civilizationInterfaceEntity.Value!.ActiveCivilization;
        var model = _activeCivilizationBag.CivilizationModel;

        _option.Open();
        _option.Reset();
        _activeCivilizationBag.CivilizationModel.BankCore.CancelIntention();
        UpdateWindow(model);

        foreach (var select in _option.Selects)
        {
            select.Value.BgTexture!.BackgroundColor = SELECT_NONACTIVE_COLOR;
        }

        if (_option.Selects.Count > 0)
            OnSelectActiveInHandler(_option.Selects[0]);

        _backgroundTexture.BackgroundColor = _activeCivilizationBag.CivilizationColor;
    }

    public void OnExit()
    {
        _option.Close();
        foreach (var select in _option.Selects)
        {
            if (select.IsSelected)
                select.SelectOut();
        }
        _selectedEntity = SalesEntities.None;
        _activeCivilizationBag.CivilizationModel.BankCore.CancelIntention();
    }

    private void UpdateWindow(CivilizationModelBase civilizationModel)
    {
        var bank = (BankTowerBase)civilizationModel.GetTower(TowerType.Bank).Tag!;
        var warrior = (WarriorHeroBase)civilizationModel.GetHero(HeroType.Warrior).Tag!;
        var archer = (ArcherHeroBase)civilizationModel.GetHero(HeroType.Archer).Tag!;

        foreach (var value in _civilizationDisplayValues)
        {
            if (value.EntityType == SalesEntities.Bank)
            {
                WriteSelectInfo(value,
                    bank.Name, new string(' ', _windowHeaders.Damage.Width), bank.Health.ToString(), bank.Armor.ToString(),
                    new string(' ', _windowHeaders.Strong.Width), bank.SummarizeValue.ToString(), bank.Cost.ToString());
            }
            else if (value.EntityType == SalesEntities.Warrior)
            {
                WriteSelectInfo(value,
                    warrior.Name, warrior.Damage.ToString(), warrior.Health.ToString(), warrior.Armor.ToString(),
                    warrior.AttackPlus >= 0 ? $"+{warrior.AttackPlus}" : $"{warrior.AttackPlus}",
                    new string(' ', _windowHeaders.Bank.Width), warrior.Cost.ToString());
            }
            else if (value.EntityType == SalesEntities.Archer)
            {
                WriteSelectInfo(value,
                    archer.Name, archer.Damage.ToString(), archer.Health.ToString(), archer.Armor.ToString(),
                    archer.AttackPlus >= 0 ? $"+{archer.AttackPlus}" : $"{archer.AttackPlus}",
                    new string(' ', _windowHeaders.Bank.Width), archer.Cost.ToString());
            }
        }
    }

    private void WriteSelectInfo(CivilizationDisplayValue civ, string entityName, string damage, string health, string armor, string strong, string summarize, string cost)
    {
        civ.Label.WriteToBuffer(entityName);
        civ.Damage.WriteToBuffer(damage);
        civ.Health.WriteToBuffer(health);
        civ.Armor.WriteToBuffer(armor);
        civ.Strong.WriteToBuffer(strong);
        civ.Bank.WriteToBuffer(summarize);
        civ.Cost.WriteToBuffer(cost);
    }

    private void InitializeButtonLabelsNode(Canvas canvas)
    {
        _buttonLabelsNode = new ModelNode(new Texture(canvas.Width, 1));

        var prevBtnLabelNode = new ModelNode(new Texture("[^] prev", ConsoleColor.Gray, ConsoleColor.Black) { IgnoreSet = [] });
        var nextBtnLabelNode = new ModelNode(new Texture("[v] next", ConsoleColor.Gray, ConsoleColor.Black) { IgnoreSet = [] });
        var selectBtnLabelNode = new ModelNode(new Texture("[Enter]-select", ConsoleColor.Gray, ConsoleColor.Black));
        var exitBtnLabelNode = new ModelNode(new Texture("[E]xit", ConsoleColor.Gray, ConsoleColor.Black));

        _buttonLabelsNode.AddChild(prevBtnLabelNode);
        _buttonLabelsNode.AddChild(nextBtnLabelNode);
        _buttonLabelsNode.AddChild(selectBtnLabelNode);
        _buttonLabelsNode.AddChild(exitBtnLabelNode);

        _buttonLabelsNode.ApplyStyle(style =>
        {
            style.Display = Display.Flex;
            style.FlexPath = FlexPath.FlexRow;
            style.JustifyContent = FlexPosition.SpaceAround;
            style.Y = canvas.Height - 1;
        });

        _buttonLabelsNode.UpdateStyleBFS();
    }

    private void InitializeOutput(Canvas canvas)
    {
        _output = new Output(canvas.Width - GAP, 2, ConsoleColor.Black, ConsoleColor.Red);
        _output.Texture.ZIndex = 30;

        _output.Texture.X = GAP / 2;
        _output.Texture.Y = 1;
    }

    private void InitializeOption(Canvas canvas)
    {
        var model = new ModelNode(new Texture(canvas.Width, canvas.Height));

        _windowTexture = new Texture(canvas.Width - GAP * 2, canvas.Height - GAP * 3, ' ', backgroundColor: ConsoleColor.Black) { IgnoreSet = [], ZIndex = 0 };
        _window = new ModelNode(_windowTexture);
        model.AddChild(_window);

        _windowHeaders.BgTexture = new Texture(_windowTexture.Width - GAP, 3, ' ') { IgnoreSet = [], ZIndex = 2 };

        var head = CreateSelectNode(_windowHeaders, ConsoleColor.White);
        _window.AddChild(head);

        ModelNode selects = new ModelNode(new Texture(_windowHeaders.BgTexture.Width, _windowHeaders.BgTexture.Height * 3 + _civilizationDisplayValues.Count - 1));
        foreach (var value in _civilizationDisplayValues)
        {
            value.BgTexture = new Texture(_windowHeaders.BgTexture.Width, 3) { IgnoreSet = [], ZIndex = 2 };

            _option.AddSelect("", new CivilizationSelectValue(value));

            var selectNode = CreateSelectNode(value);

            selects.AddChild(selectNode);
        }
        _window.AddChild(selects);

        selects.ApplyStyle(style =>
        {
            style.Display = Display.Flex;
            style.FlexPath = FlexPath.FlexColumn;
            style.JustifyContent = FlexPosition.SpaceBetween;
        });

        _window.ApplyStyle(style =>
        {
            style.Display = Display.Flex;
            style.FlexPath = FlexPath.FlexColumn;
            style.JustifyContent = FlexPosition.SpaceAround;
            style.FlexPosition = FlexPosition.Center;
        });

        model.ApplyStyle(style =>
        {
            style.Display = Display.Flex;
            style.FlexPath = FlexPath.FlexColumn;
            style.JustifyContent = FlexPosition.Center;
            style.FlexPosition = FlexPosition.Center;
        });

        model.UpdateStyleBFS();
    }

    private ModelNode CreateSelectNode(CivilizationDisplayValue civ, ConsoleColor? color = null, ConsoleColor? bgColor = null)
    {
        ArgumentNullException.ThrowIfNull(civ.BgTexture);

        var selectBgNode = new ModelNode(civ.BgTexture);

        var iconNode = new ModelNode(civ.Icon);
        var labelNode = new ModelNode(civ.Label);
        var damageNode = new ModelNode(civ.Damage);
        var healthNode = new ModelNode(civ.Health);
        var armorNode = new ModelNode(civ.Armor);
        var strongNode = new ModelNode(civ.Strong);
        var bankNode = new ModelNode(civ.Bank);
        var costNode = new ModelNode(civ.Cost);

        var leftPart = new ModelNode(new Texture(iconNode.Texture.Width + labelNode.Texture.Width + 2, 1));
        var centerPart = new ModelNode(new Texture(damageNode.Texture.Width + healthNode.Texture.Width + armorNode.Texture.Width + strongNode.Texture.Width + bankNode.Texture.Width + GAP * 3, 1));

        leftPart.AddChild(iconNode);
        leftPart.AddChild(labelNode);
        leftPart.ApplyStyle(ModelNodeStyles.ButtonLabelsStyling);
        leftPart.Style.X = 2;

        costNode.Style.X = -2;

        centerPart.AddChild(damageNode);
        centerPart.AddChild(healthNode);
        centerPart.AddChild(armorNode);
        centerPart.AddChild(strongNode);
        centerPart.AddChild(bankNode);
        centerPart.ApplyStyle(ModelNodeStyles.ButtonLabelsStyling);

        selectBgNode.AddChild(leftPart);
        selectBgNode.AddChild(centerPart);
        selectBgNode.AddChild(costNode);
        selectBgNode.ApplyStyle(ModelNodeStyles.ButtonLabelsStyling);
        selectBgNode.Style.FlexPosition = FlexPosition.Center;

        if (color is not null)
        {
            selectBgNode.Style.Color = color;
            iconNode.Style.Color = color;
            labelNode.Style.Color = color;
            damageNode.Style.Color = color;
            healthNode.Style.Color = color;
            armorNode.Style.Color = color;
            strongNode.Style.Color = color;
            bankNode.Style.Color = color;
            costNode.Style.Color = color;
        }
        if (bgColor is not null)
        {
            selectBgNode.Style.BackgroundColor = bgColor;
            iconNode.Style.BackgroundColor = bgColor;
            labelNode.Style.BackgroundColor = bgColor;
            damageNode.Style.BackgroundColor = bgColor;
            healthNode.Style.BackgroundColor = bgColor;
            armorNode.Style.BackgroundColor = bgColor;
            strongNode.Style.BackgroundColor = bgColor;
            bankNode.Style.BackgroundColor = bgColor;
            costNode.Style.BackgroundColor = bgColor;
        }

        civ.Icon.ZIndex = 3;
        civ.Label.ZIndex = 3;
        civ.Damage.ZIndex = 3;
        civ.Health.ZIndex = 3;
        civ.Armor.ZIndex = 3;
        civ.Strong.ZIndex = 3;
        civ.Bank.ZIndex = 3;
        civ.Cost.ZIndex = 3;

        return selectBgNode;
    }
}