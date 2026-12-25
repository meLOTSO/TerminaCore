using Game.Entities.Civilizations;
using TerminaCore.DOMCore;
using TerminaCore.EntityCore;
using TerminaCore.TerminaApplicationCore.Abstract;
using TerminaCore.TerminaApplicationCore.Abstract.GameBasicFunctional;
using TerminaCore.TerminaApplicationCore.Contexts;
using TerminaCore.TerminaApplicationCore.Extensions;
using TerminaCore.Graphics;

public class HeroStepEnvironment : TerminaEnvironmentBase, IControl, IDrawable, IOpenEnvironment, IUpdateable, IExitEnvironment
{
    private const char IGNORE_CHAR = '*';
    private const int GAP = 4;
    private const ConsoleColor BTN_FG_COLOR = ConsoleColor.Gray;
    private const ConsoleColor BTN_BG_COLOR = ConsoleColor.Black;

    private Entity<CivilizationsInterface> _civilizationsInterfaceEntity = null!;
    private Entity<ActiveHero> _activeHeroEntity = null!;
    private Entity<MapNode> _mapNodeEntity = null!;
    private Texture _maskTexture = null!;
    private Texture _viewModeBtnLabelTexture = new Texture("[V]iew_mode", BTN_FG_COLOR, BTN_BG_COLOR);
    private ModelNode _btnLabelsNode = null!;
    private bool _showBtnLabels = true;
    private HashSet<(int X, int Y)> _validCoords = [];
    private Game.Tools.Timer _timer = new Game.Tools.Timer(0.4f);
    private bool _showDamageArea = false;
    private ConsoleColor? _damageAreaBgColor;
    private (int X, int Y) _oldPos;

    public void Draw(DrawContext context)
    {
        _mapNodeEntity.Value!.Map.ForEachBFS(node => context.Draw(node.Texture));
        context.Draw(_maskTexture);
        if (_showDamageArea)
            context.Draw(_activeHeroEntity.Value!.Hero!.DamageAreaTexture);
        if (_showBtnLabels)
            _btnLabelsNode.ForEachBFS(node => context.Draw(node.Texture));
        context.Draw(_viewModeBtnLabelTexture);
    }

    public void OnKeyPress(ControlContext controlContext)
    {
        switch (controlContext.Key)
        {
            case ConsoleKey.RightArrow: MoveHero(1, 0); break;
            case ConsoleKey.LeftArrow: MoveHero(-1, 0); break;
            case ConsoleKey.UpArrow: MoveHero(0, -1); break;
            case ConsoleKey.DownArrow: MoveHero(0, 1); break;
            case ConsoleKey.V: _showBtnLabels = !_showBtnLabels; break;
            case ConsoleKey.E:
                ResetHeroPosition();
                TerminaApplicationContext.SetState(GameState.CivilizationAttack);
                break;
            case ConsoleKey.Enter:
                var hero = _activeHeroEntity.Value!.Hero!;
                if (hero.X != _oldPos.X || hero.Y != _oldPos.Y)
                    TerminaApplicationContext.Entities.GetEntity<AviableHeroes>().Value!.Walked(hero);
                TerminaApplicationContext.SetState(GameState.HeroAttack);
                break;
        }
    }

    private void MoveHero(int dx, int dy)
    {
        (int X, int Y) newPos = (_activeHeroEntity.Value!.Hero!.X + dx, _activeHeroEntity.Value!.Hero!.Y + dy);
        if (_validCoords.Contains(newPos))
        {
            _activeHeroEntity.Value!.Hero!.SetXY(newPos.X, newPos.Y);
        }
    }

    private void ResetHeroPosition()
    {
        _activeHeroEntity.Value!.Hero!.SetXY(_oldPos.X, _oldPos.Y);
    }

    public void Update(UpdateContext updateContext)
    {
        _timer.Update(updateContext);
    }

    public void OnExit()
    {
        _timer.Stop();
        _activeHeroEntity.Value!.Hero!.DamageAreaTexture.BackgroundColor = _damageAreaBgColor;
    }

    public void OnOpen()
    {
        _showBtnLabels = true;
        _validCoords.Clear();
        _timer.Reset();
        _timer.Start();

        var hero = _activeHeroEntity.Value!.Hero!;
        _oldPos.X = hero.X;
        _oldPos.Y = hero.Y;
        _damageAreaBgColor = hero.DamageAreaTexture.BackgroundColor;
        hero.DamageAreaTexture.BackgroundColor = ConsoleColor.DarkYellow;

        int maskStride = _maskTexture.Width + 1;
        for (int row = 0; row < _maskTexture.Height; row++)
        {
            _maskTexture.Buffer.AsSpan(row * maskStride, _maskTexture.Width).Fill(IGNORE_CHAR);
        }
        _maskTexture.BackgroundColor = hero.StepAreaTexture.BackgroundColor;

        int stride = hero.StepAreaTexture.Width + 1;
        for (int i = 0; i < hero.StepAreaTexture.Height; i++)
        {
            for (int k = 0; k < hero.StepAreaTexture.Width; k++)
            {
                char symbol = hero.StepAreaTexture.Buffer[stride * i + k];
                if (hero.StepAreaTexture.IgnoreSet.Contains(symbol))
                    continue;

                int worldX = hero.StepAreaTexture.X + k;
                int worldY = hero.StepAreaTexture.Y + i;
                if (worldX >= 0 && worldX < _maskTexture.Width && worldY >= 0 && worldY < _maskTexture.Height)
                {
                    _validCoords.Add((worldX, worldY));
                    _maskTexture.TrySetSymbol(worldY, worldX, ' ');
                }
            }
        }

        foreach (var bag in _civilizationsInterfaceEntity.Value!.CivilizationBags)
        {
            foreach (var h in bag.CivilizationModel.Heroes)
            {
                _validCoords.Remove((h.Texture.X, h.Texture.Y));
                _maskTexture.TrySetSymbol(h.Texture.Y, h.Texture.X, IGNORE_CHAR);
            }

            foreach (var t in bag.CivilizationModel.Towers)
            {
                _validCoords.Remove((t.Texture.X, t.Texture.Y));
                _maskTexture.TrySetSymbol(t.Texture.Y, t.Texture.X, IGNORE_CHAR);
            }
        }

        _validCoords.RemoveWhere(pos =>
        {
            bool ignore = !_mapNodeEntity.Value!.IsWalkableCoord(pos.X, pos.Y);
            if (ignore) _maskTexture.TrySetSymbol(pos.Y, pos.X, IGNORE_CHAR);
            return ignore;
        });

        _validCoords.Add((hero.Texture.X, hero.Texture.Y));
        _maskTexture.TrySetSymbol(hero.Texture.Y, hero.Texture.X, ' ');
    }

    public override void Initialize(TerminaApplicationContext context)
    {
        base.Initialize(context);
        var canvas = context.GetCanvasRequired();

        _civilizationsInterfaceEntity = context.Entities.GetEntity<CivilizationsInterface>();
        _activeHeroEntity = context.Entities.GetEntity<ActiveHero>();
        _mapNodeEntity = context.Entities.GetEntity<MapNode>();
        _maskTexture = new Texture(canvas.Width, canvas.Height) { IgnoreSet = [IGNORE_CHAR], ZIndex = -1 };

        _timer.OnTimeout += timer =>
        {
            _showDamageArea = !_showDamageArea;
        };

        InitializeBtnLabels(canvas);
    }

    private void InitializeBtnLabels(Canvas canvas)
    {
        _btnLabelsNode = new ModelNode(new Texture(canvas.Width - GAP * 2, 1));

        var moveBtnLabelNode = new ModelNode(new Texture("[^] [v] [>] [<]", BTN_FG_COLOR, BTN_BG_COLOR));
        var wentBtnLabelNode = new ModelNode(new Texture("[Enter]-set_position", BTN_FG_COLOR, BTN_BG_COLOR));
        var exitBtnLabelNode = new ModelNode(new Texture("[E]xit", BTN_FG_COLOR, BTN_BG_COLOR));
        var viewModeBtnLabel = new ModelNode(_viewModeBtnLabelTexture);

        var leftNode = new ModelNode(new Texture(moveBtnLabelNode.Texture.Width + wentBtnLabelNode.Texture.Width + GAP, 1));
        var rightNode = new ModelNode(new Texture(exitBtnLabelNode.Texture.Width + viewModeBtnLabel.Texture.Width + GAP, 1));

        leftNode.AddChild(moveBtnLabelNode);
        leftNode.AddChild(wentBtnLabelNode);
        leftNode.ApplyStyle(ModelNodeStyles.ButtonLabelsStyling);

        rightNode.AddChild(exitBtnLabelNode);
        rightNode.AddChild(viewModeBtnLabel);
        rightNode.ApplyStyle(ModelNodeStyles.ButtonLabelsStyling);

        _btnLabelsNode.AddChild(leftNode);
        _btnLabelsNode.AddChild(rightNode);
        _btnLabelsNode.ApplyStyle(ModelNodeStyles.ButtonLabelsStyling);
        _btnLabelsNode.Style.X = GAP;
        _btnLabelsNode.Style.Y = canvas.Height - 1;

        _btnLabelsNode.UpdateStyleBFS();
    }
}