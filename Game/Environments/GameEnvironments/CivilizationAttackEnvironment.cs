using System.Net.Mime;
using Game.Display;
using Game.Entities.Abstract;
using Game.Entities.Civilizations;
using Game.Entities.Civilizations.Enums;
using Game.Environments;
using Game.Tools.Abstract;
using TerminaCore.DOMCore;
using TerminaCore.DOMCore.Enums;
using TerminaCore.EntityCore;
using TerminaCore.TerminaApplicationCore.Abstract;
using TerminaCore.TerminaApplicationCore.Abstract.GameBasicFunctional;
using TerminaCore.TerminaApplicationCore.Contexts;
using TerminaCore.TerminaApplicationCore.Extensions;
using TerminaCore.Graphics;

public class CivilizationAttackEnvironment : TerminaEnvironmentBase, IDrawable, IControl, IOpenEnvironment, IExitEnvironment
{
    private const int GAP = 4;

    private Entity<CivilizationsInterface> _civilizationInterfaceEntity = null!;
    private Entity<MapNode> _mapNodeEntity = null!;
    private Entity<AviableHeroes> _heroesEntity = null!;
    private CivilizationBag _activeCivilizationBag;
    private Texture _viewModeBtnLabelTexture = new Texture("[V]iew_mode", ConsoleColor.Gray, ConsoleColor.Black);
    private bool _showButtonsLabels = true;
    private ModelNode _buttonLabelsNode = null!;
    private Indexator<HeroBase> _heroesIndexator = null!;
    private ConsoleColor? _defaultHeroBgColor;
    private Output _output = null!;
    private bool _outputShow = false;

    private void OnIndexInHandler(HeroBase hero)
    {
        hero.Texture.BackgroundColor = ConsoleColor.Black;
    }

    private void OnIndexOutHandler(HeroBase hero)
    {
        if (_heroesEntity.Value!.IsWalked(hero))
            hero.Texture.BackgroundColor = ConsoleColor.Gray;
        else hero.Texture.BackgroundColor = _defaultHeroBgColor;
    }

    public void Draw(DrawContext context)
    {
        _mapNodeEntity.Value!.Map.ForEachBFS(node => context.Draw(node.Texture));
        if (_showButtonsLabels)
            _buttonLabelsNode.ForEachBFS(node => context.Draw(node.Texture));
        context.Draw(_viewModeBtnLabelTexture);
        _output.Draw(context);
    }

    public void OnKeyPress(ControlContext controlContext)
    {
        switch (controlContext.Key)
        {
            case ConsoleKey.Enter when _outputShow:
                _output.Hide();
                _outputShow = false;
                break;
            case ConsoleKey.LeftArrow when !_outputShow: _heroesIndexator.TryPrevIndex(); break;
            case ConsoleKey.RightArrow when !_outputShow: _heroesIndexator.TryNextIndex(); break;
            case ConsoleKey.Enter when !_outputShow: SelectHero(); break;
            case ConsoleKey.E when !_outputShow: TerminaApplicationContext.SetState(GameState.CivilizationMenu); break;
            case ConsoleKey.V: _showButtonsLabels = !_showButtonsLabels; break;
        }
    }

    private void SelectHero()
    {
        if (!_heroesIndexator.TryGetCurrentValue(out HeroBase? hero))
        {
            _output.Show();
            _outputShow = true;
            return;
        }
        TerminaApplicationContext.Entities.ReplaceEntity<ActiveHero>(new ActiveHero(hero!, _activeCivilizationBag));
        if (_heroesEntity.Value!.IsWalked(hero!))
            TerminaApplicationContext.SetState(GameState.HeroAttack);
        else
            TerminaApplicationContext.SetState(GameState.HeroStep);
    }

    public void OnOpen()
    {
        _activeCivilizationBag = _civilizationInterfaceEntity.Value!.ActiveCivilization;
        _defaultHeroBgColor = _activeCivilizationBag.CivilizationModel.GetHero(HeroType.Warrior).BackgroundColor;
        var availableHeroes = _heroesEntity.Value!.Heroes;

        foreach (var hero in _activeCivilizationBag.CivilizationModel.Heroes)
        {
            if (availableHeroes.ContainsKey(hero))
                OnIndexOutHandler(hero);
            else
                hero.BackgroundColor = ConsoleColor.DarkGray;
        }

        _heroesIndexator = new Indexator<HeroBase>(_heroesEntity.Value!.Heroes.Keys.ToList());
        _heroesIndexator.OnIndexIn += OnIndexInHandler;
        _heroesIndexator.OnIndexOut += OnIndexOutHandler;

        if (_heroesEntity.Value!.Heroes.Count > 0)
        {
            _heroesIndexator.Reset();
            if (_heroesIndexator.TryGetCurrentValue(out HeroBase? firstAviable))
                OnIndexInHandler(firstAviable!);
        }
    }

    public void OnExit()
    {
        _output.Hide();
        _outputShow = false;
        _showButtonsLabels = true;

        if (_heroesIndexator.TryGetCurrentValue(out HeroBase? hero) && hero is not null)
        {
            if (_heroesEntity.Value!.Heroes.ContainsKey(hero))
                OnIndexOutHandler(hero);
            else
                hero.Texture.BackgroundColor = ConsoleColor.DarkGray;
        }
    }

    public override void Initialize(TerminaApplicationContext context)
    {
        base.Initialize(context);
        var canvas = context.GetCanvasRequired();

        _civilizationInterfaceEntity = context.Entities.GetEntity<CivilizationsInterface>();
        _mapNodeEntity = context.Entities.GetEntity<MapNode>();
        _heroesEntity = context.Entities.GetEntity<AviableHeroes>();

        InitializeButtonLabelsMenu(canvas);
        InitializeOutput(canvas);
    }

    private void InitializeButtonLabelsMenu(Canvas canvas)
    {
        _buttonLabelsNode = new ModelNode(new Texture(canvas.Width, 1, ' ', null, null) { IgnoreSet = [] });
        const int GAP = 4;

        var prevBtnLabel = new ModelNode(new Texture("[<] prev", ConsoleColor.Gray, ConsoleColor.Black) { IgnoreSet = [] });
        var nextBtnLabel = new ModelNode(new Texture("[>] next", ConsoleColor.Gray, ConsoleColor.Black) { IgnoreSet = [] });
        var selectBtnLabel = new ModelNode(new Texture("[Enter]-select", foregroundColor: ConsoleColor.Gray, backgroundColor: ConsoleColor.Black));
        var exitBtnLabel = new ModelNode(new Texture("[E]xit", foregroundColor: ConsoleColor.Gray, backgroundColor: ConsoleColor.Black));
        var viewModeBtnLabel = new ModelNode(_viewModeBtnLabelTexture);

        var leftPart = new ModelNode(new Texture(prevBtnLabel.Texture.Width + nextBtnLabel.Texture.Width + selectBtnLabel.Texture.Width + GAP * 2, 1));
        var rightPart = new ModelNode(new Texture(exitBtnLabel.Texture.Width + viewModeBtnLabel.Texture.Width + GAP, 1));

        leftPart.AddChild(prevBtnLabel);
        leftPart.AddChild(nextBtnLabel);
        leftPart.AddChild(selectBtnLabel);
        leftPart.ApplyStyle(ModelNodeStyles.ButtonLabelsStyling);
        leftPart.Style.X = GAP;

        rightPart.AddChild(exitBtnLabel);
        rightPart.AddChild(viewModeBtnLabel);
        rightPart.ApplyStyle(ModelNodeStyles.ButtonLabelsStyling);
        rightPart.Style.X = -GAP;

        _buttonLabelsNode.AddChild(leftPart);
        _buttonLabelsNode.AddChild(rightPart);

        _buttonLabelsNode.ApplyStyle(ModelNodeStyles.ButtonLabelsStyling);
        _buttonLabelsNode.Style.Y = canvas.Height - 1;

        _buttonLabelsNode.UpdateStyleBFS();

        prevBtnLabel.Texture.ZIndex = 20;
        nextBtnLabel.Texture.ZIndex = 20;
        selectBtnLabel.Texture.ZIndex = 20;
        exitBtnLabel.Texture.ZIndex = 20;
        viewModeBtnLabel.Texture.ZIndex = 20;
    }

    private void InitializeOutput(Canvas canvas)
    {
        _output = new Output(canvas.Width - GAP, 2);
        _output.SetText("Герой не выбран.");
        _output.Texture.X = GAP / 2;
        _output.Texture.Y = 4;
        _output.Texture.ZIndex = 30;
    }
}