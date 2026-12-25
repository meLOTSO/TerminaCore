using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Game.Display;
using Game.Entities;
using Game.Entities.Abstract;
using Game.Entities.Civilizations;
using Game.Entities.Civilizations.Abstract;
using Game.Entities.Civilizations.Enums;
using Game.Enums;
using TerminaCore.DOMCore;
using TerminaCore.DOMCore.Abstract;
using TerminaCore.EntityCore;
using TerminaCore.TerminaApplicationCore.Abstract;
using TerminaCore.TerminaApplicationCore.Abstract.GameBasicFunctional;
using TerminaCore.TerminaApplicationCore.Builder;
using TerminaCore.TerminaApplicationCore.Contexts;
using TerminaCore.TerminaApplicationCore.Extensions;
using TerminaCore.Graphics;

public class CivilizationAddEntityEnvironment : TerminaEnvironmentBase, IControl, IDrawable, IOpenEnvironment, IExitEnvironment
{
    private const int GAP = 4;
    private const char MASK_IGNORE_CHAR = '*';

    private Entity<CivilizationsInterface> _civilizationInterfaceEntity = null!;
    private Entity<MapNode> _mapNodeEntity = null!;
    private Entity<EntityForBuyBag> _entityForBuyBagEntity = null!;
    private CivilizationBag _activeCivilizationBag;
    private ModelNode _buttonLabelsMenuNode = null!;
    private Texture _viewModeBtnLabel = new Texture("[V]iew_mode", ConsoleColor.Gray, ConsoleColor.Black);
    private bool _showBtnLabels = true;
    private HashSet<(int X, int Y)> _validCoords = [];
    private Dictionary<HeroBase, HashSet<(int X, int Y)>> _heroSpawnAreas = [];
    private Texture _pos = new Texture(1, 1, '#', backgroundColor: ConsoleColor.Black);
    private Canvas _canvas = null!;
    private Output _output = null!;
    private bool _notFoundPositionForAdd = false;
    private Texture _maskTexture = null!;

    public override void Initialize(TerminaApplicationContext context)
    {
        base.Initialize(context);
        _canvas = context.GetCanvasRequired();

        _civilizationInterfaceEntity = context.Entities.GetEntity<CivilizationsInterface>();
        _mapNodeEntity = context.Entities.GetEntity<MapNode>();
        _entityForBuyBagEntity = context.Entities.GetEntity<EntityForBuyBag>();
        _maskTexture = new Texture(_canvas.Width, _canvas.Height) { IgnoreSet = [MASK_IGNORE_CHAR], ZIndex = -1 };

        InitializeButtonLabelsNode(_canvas);
        InitializeOutput(_canvas);
    }

    public void OnOpen()
    {
        _notFoundPositionForAdd = false;
        _output.Hide();
        UpdatePosSymbol();

        _activeCivilizationBag = _civilizationInterfaceEntity.Value!.ActiveCivilization;
        int cost = _entityForBuyBagEntity.Value!.EntityForBuy switch
        {
            SalesEntities.Bank => (_activeCivilizationBag.CivilizationModel.GetTower(TowerType.Bank).Tag as ICostEntity)!.Cost,
            SalesEntities.Warrior => (_activeCivilizationBag.CivilizationModel.GetHero(HeroType.Warrior).Tag as ICostEntity)!.Cost,
            SalesEntities.Archer => (_activeCivilizationBag.CivilizationModel.GetHero(HeroType.Archer).Tag as ICostEntity)!.Cost,
            _ => 0
        };
        _activeCivilizationBag.CivilizationModel.BankCore.IntentionToSummarize(-cost);

        _pos.ForegroundColor = _activeCivilizationBag.CivilizationColor;
        _maskTexture.BackgroundColor = _activeCivilizationBag.CivilizationColor;

        if (!OpenEntityForAdd(_activeCivilizationBag.CivilizationModel))
        {
            _output.Show();
            _notFoundPositionForAdd = true;
        }
        else
        {
            OpenMaskBuilder(_activeCivilizationBag);
        }
    }

    public void OnExit()
    {
        _activeCivilizationBag.CivilizationModel.BankCore.CancelIntention();
        _entityForBuyBagEntity.Value!.Clear();
    }

    public void Draw(DrawContext context)
    {
        _mapNodeEntity.Value!.Map.ForEachBFS(node => context.Draw(node.Texture));
        context.Draw(_maskTexture);
        if (!_notFoundPositionForAdd)
            context.Draw(_pos);
        if (_showBtnLabels)
            _buttonLabelsMenuNode.ForEachBFS(node => context.Draw(node.Texture));
        context.Draw(_viewModeBtnLabel);
        _output.Draw(context);
    }

    public void OnKeyPress(ControlContext controlContext)
    {
        if (controlContext.Key == ConsoleKey.Enter)
        {
            _output.Hide();
            if (!_notFoundPositionForAdd)
                AddEntity();
            TerminaApplicationContext.SetState(GameState.CivilizationMenu);
        }
        else if (controlContext.Key == ConsoleKey.E)
        {
            TerminaApplicationContext.SetState(GameState.CivilizationMenu);
        }
        else if (controlContext.Key == ConsoleKey.V)
        {
            _showBtnLabels = !_showBtnLabels;
        }
        else if (controlContext.Key == ConsoleKey.RightArrow)
        {
            MovePos(1, 0);
        }
        else if (controlContext.Key == ConsoleKey.LeftArrow)
        {
            MovePos(-1, 0);
        }
        else if (controlContext.Key == ConsoleKey.UpArrow)
        {
            MovePos(0, -1);
        }
        else if (controlContext.Key == ConsoleKey.DownArrow)
        {
            MovePos(0, 1);
        }
    }

    private void MovePos(int dx, int dy)
    {
        if (_validCoords.Count == 0 || _heroSpawnAreas.Count == 0) return;

        int newX = _pos.X + dx;
        int newY = _pos.Y + dy;

        if (_validCoords.Contains((newX, newY)))
        {
            _pos.X = newX;
            _pos.Y = newY;
            return;
        }

        var currentHero = _heroSpawnAreas
            .FirstOrDefault(kvp => kvp.Value.Contains((_pos.X, _pos.Y)))
            .Key;

        if (currentHero is null)
            return;

        var orderedHeroes = (dx, dy) switch
        {
            (1, 0) => _heroSpawnAreas.Keys.OrderBy(h => h.X).ThenBy(h => h.Y).ToList(),
            (-1, 0) => _heroSpawnAreas.Keys.OrderByDescending(h => h.X).ThenBy(h => h.Y).ToList(),
            (0, 1) => _heroSpawnAreas.Keys.OrderBy(h => h.Y).ThenBy(h => h.X).ToList(),
            (0, -1) => _heroSpawnAreas.Keys.OrderByDescending(h => h.Y).ThenBy(h => h.X).ToList(),
            _ => _heroSpawnAreas.Keys.ToList()
        };

        int currentIndex = orderedHeroes.IndexOf(currentHero);
        if (currentIndex < 0)
            return;

        for (int offset = 1; offset <= orderedHeroes.Count; offset++)
        {
            var targetHero = orderedHeroes[(currentIndex + offset) % orderedHeroes.Count];
            var targetArea = _heroSpawnAreas[targetHero];
            if (targetArea.Count == 0)
                continue;

            var targetCell = (dx, dy) switch
            {
                (1, 0) => targetArea.OrderBy(p => p.X).ThenBy(p => Math.Abs(p.Y - _pos.Y)).First(),
                (-1, 0) => targetArea.OrderByDescending(p => p.X).ThenBy(p => Math.Abs(p.Y - _pos.Y)).First(),
                (0, 1) => targetArea.OrderBy(p => p.Y).ThenBy(p => Math.Abs(p.X - _pos.X)).First(),
                (0, -1) => targetArea.OrderByDescending(p => p.Y).ThenBy(p => Math.Abs(p.X - _pos.X)).First(),
                _ => targetArea.First()
            };

            _pos.X = targetCell.X;
            _pos.Y = targetCell.Y;
            return;
        }
    }

    private void InitializeOutput(Canvas canvas)
    {
        _output = new Output(_canvas.Width - GAP * 2, 3);
        _output.Texture.X = GAP;
        _output.Texture.Y = GAP / 2;
        _output.Texture.ZIndex = 30;
        _output.SetText("Нет пространства для добавления сущности.");
    }

    private void InitializeButtonLabelsNode(Canvas canvas)
    {
        _buttonLabelsMenuNode = new ModelNode(new Texture(canvas.Width, 1));
        const int GAP = 4;

        var stepsNode = new ModelNode(new Texture("[^] [v] [>] [<]", ConsoleColor.Gray, ConsoleColor.Black));
        var addBtnLabelNode = new ModelNode(new Texture("[Enter]-add", ConsoleColor.Gray, ConsoleColor.Black));
        var exitBtnLabelNode = new ModelNode(new Texture("[E]xit", ConsoleColor.Gray, ConsoleColor.Black));
        var viewModeBtnLabelNode = new ModelNode(_viewModeBtnLabel);

        var leftPart = new ModelNode(new Texture(stepsNode.Texture.Width + addBtnLabelNode.Texture.Width + GAP, 1));
        leftPart.AddChild(stepsNode);
        leftPart.AddChild(addBtnLabelNode);
        leftPart.ApplyStyle(ModelNodeStyles.ButtonLabelsStyling);
        leftPart.Style.X = GAP;

        var rightPart = new ModelNode(new Texture(exitBtnLabelNode.Texture.Width + viewModeBtnLabelNode.Texture.Width + GAP, 1));
        rightPart.AddChild(exitBtnLabelNode);
        rightPart.AddChild(viewModeBtnLabelNode);
        rightPart.ApplyStyle(ModelNodeStyles.ButtonLabelsStyling);
        rightPart.Style.X = -GAP;

        _buttonLabelsMenuNode.AddChild(leftPart);
        _buttonLabelsMenuNode.AddChild(rightPart);

        _buttonLabelsMenuNode.ApplyStyle(ModelNodeStyles.ButtonLabelsStyling);
        _buttonLabelsMenuNode.Style.Y = canvas.Height - 1;

        _buttonLabelsMenuNode.Texture.ZIndex = 20;
        stepsNode.Texture.ZIndex = 21;
        addBtnLabelNode.Texture.ZIndex = 21;
        exitBtnLabelNode.Texture.ZIndex = 21;
        viewModeBtnLabelNode.Texture.ZIndex = 21;

        _buttonLabelsMenuNode.UpdateStyleBFS();
    }

    private bool OpenEntityForAdd(CivilizationModelBase model)
    {
        _heroSpawnAreas.Clear();
        _validCoords.Clear();

        HashSet<(int X, int Y)> allAreaCoords = [];
        foreach (var bag in _civilizationInterfaceEntity.Value!.CivilizationBags)
        {
            foreach (var hero in bag.CivilizationModel.Heroes)
                AddTextureCoords(hero.Texture, allAreaCoords);

            foreach (var tower in bag.CivilizationModel.Towers)
                AddTextureCoords(tower.Texture, allAreaCoords);
        }

        foreach (var hero in model.Heroes)
        {
            HashSet<(int X, int Y)> area = [];
            AddTextureCoords(hero.StepAreaTexture, area);
            area.ExceptWith(allAreaCoords);

            area.RemoveWhere(pos => !_mapNodeEntity.Value!.IsWalkableCoord(pos.X, pos.Y));

            if (area.Count > 0)
            {
                _heroSpawnAreas[hero] = area;
                _validCoords.UnionWith(area);
            }
        }

        if (_validCoords.Count == 0)
            return false;

        var start = _validCoords.First();
        _pos.X = start.X;
        _pos.Y = start.Y;
        return true;
    }

    private void OpenMaskBuilder(CivilizationBag bag)
    {
        int stride = _maskTexture.Width + 1;
        for (int i = 0; i < _maskTexture.Height; i++)
        {
            _maskTexture.Buffer.AsSpan(i * stride, _maskTexture.Width).Fill(MASK_IGNORE_CHAR);
        }

        _maskTexture.BackgroundColor = bag.CivilizationColor;

        foreach (var pos in _validCoords)
        {
            _maskTexture.SetSymbol(pos.Y, pos.X, ' ');
        }
    }

    private void AddTextureCoords(Texture texture, HashSet<(int X, int Y)> target)
    {
        int stride = texture.Width + 1;
        for (int i = 0; i < texture.Height; i++)
        {
            for (int k = 0; k < texture.Width; k++)
            {
                int posInBuffer = i * stride + k;
                char symbol = texture.Buffer[posInBuffer];
                if (texture.IgnoreSet.Contains(symbol))
                    continue;

                int x = texture.X + k;
                int y = texture.Y + i;
                if (x >= 0 && x < _canvas.Width && y >= 0 && y < _canvas.Height)
                {
                    target.Add((x, y));
                }
            }
        }
    }

    private void UpdatePosSymbol()
    {
        switch (_entityForBuyBagEntity.Value!.EntityForBuy)
        {
            case SalesEntities.Bank: _pos.SetSymbol(0, 0, '$'); break;
            case SalesEntities.Warrior: _pos.SetSymbol(0, 0, '/'); break;
            case SalesEntities.Archer: _pos.SetSymbol(0, 0, 'D'); break;
            default: _pos.SetSymbol(0, 0, '#'); break;
        }
    }

    private void AddEntity()
    {
        if (!_entityForBuyBagEntity.Value!.IsSaleable) return;

        EntityBase? entity = _entityForBuyBagEntity.Value!.EntityForBuy switch
        {
            SalesEntities.Bank => _activeCivilizationBag.CivilizationModel.AddTower(TowerType.Bank),
            SalesEntities.Warrior => AddHeroHandler(HeroType.Warrior),
            SalesEntities.Archer => AddHeroHandler(HeroType.Archer),
            _ => null
        };
        if (entity is null) return;
        entity.SetXY(_pos.X, _pos.Y);

        if (entity.Tag is HeroBase hero)
        {
            hero.StepAreaTexture.BackgroundColor = _activeCivilizationBag.CivilizationColor;
            hero.DamageAreaTexture.BackgroundColor = _activeCivilizationBag.CivilizationColor;
            hero.StepAreaTexture.ZIndex = -1;
            hero.DamageAreaTexture.ZIndex = -1;

            TerminaApplicationContext.Entities.GetEntity<AviableHeroes>().Value!.Add(hero);
        }

        _activeCivilizationBag.CivilizationModel.BankCore.ApplyIntention();
        _entityForBuyBagEntity.Value!.Clear();
        _notFoundPositionForAdd = true;
    }

    private HeroBase AddHeroHandler(HeroType heroType)
    {
        var hero = _activeCivilizationBag.CivilizationModel.AddHero(heroType);
        return hero;
    }
}