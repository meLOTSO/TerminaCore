using Game.Display;
using Game.Entities.Abstract;
using Game.Entities.Civilizations;
using Game.Entities.Civilizations.Enums;
using Game.Tools.Abstract;
using TerminaCore.DOMCore;
using TerminaCore.EntityCore;
using TerminaCore.TerminaApplicationCore.Abstract;
using TerminaCore.TerminaApplicationCore.Abstract.GameBasicFunctional;
using TerminaCore.TerminaApplicationCore.Contexts;
using TerminaCore.TerminaApplicationCore.Extensions;
using TerminaCore.Graphics;

public class HeroAttackEnvironment : TerminaEnvironmentBase, IControl, IDrawable, IOpenEnvironment, IExitEnvironment
{
    private const int GAP = 4;
    private const ConsoleColor BTN_FG_COLOR = ConsoleColor.Gray;
    private const ConsoleColor BTN_BG_COLOR = ConsoleColor.Black;

    private Entity<CivilizationsInterface> _civilizationInterfaceEntity = null!;
    private Entity<ActiveHero> _activeHeroEntity = null!;
    private Entity<MapNode> _mapNodeEntity = null!;
    private Texture _viewModeBtnLabelTexture = new Texture("[V]iew_mode", BTN_FG_COLOR, BTN_BG_COLOR);
    private ModelNode _btnLabelsNode = null!;
    private bool _showBtnLabels = true;
    private List<(EntityBase Entity, CivilizationBag CivilizationBag)> _enemies = [];
    private ConsoleColor? _enemyBgColor;
    private Indexator<(EntityBase Entity, CivilizationBag CivilizationBag)> _enemiesIndexator = null!;

    public void Draw(DrawContext context)
    {
        _mapNodeEntity.Value!.Map.ForEachBFS(node => context.Draw(node.Texture));
        context.Draw(_activeHeroEntity.Value!.Hero!.DamageAreaTexture);
        if (_showBtnLabels)
            _btnLabelsNode.ForEachBFS(node => context.Draw(node.Texture));
        context.Draw(_viewModeBtnLabelTexture);
    }

    public void OnKeyPress(ControlContext controlContext)
    {
        switch (controlContext.Key)
        {
            case ConsoleKey.RightArrow: _enemiesIndexator.TryNextIndex(); break;
            case ConsoleKey.LeftArrow: _enemiesIndexator.TryPrevIndex(); break;
            case ConsoleKey.V: _showBtnLabels = !_showBtnLabels; break;
            case ConsoleKey.E: TerminaApplicationContext.SetState(GameState.CivilizationAttack); break;
            case ConsoleKey.Enter: AttackEnemy(); break;
        }
    }

    private void AttackEnemy()
    {
        var hero = _activeHeroEntity.Value!.Hero!;

        if (!_enemiesIndexator.TryGetCurrentValue(out (EntityBase Entity, CivilizationBag CivilizationBag) enemy))
        {
            TerminaApplicationContext.SetState(GameState.CivilizationAttack);
            return;
        }

        TerminaApplicationContext.Entities.GetEntity<AviableHeroes>().Value!.Remove(hero);
        TerminaApplicationContext.Entities.ReplaceEntity<ActiveHero>(new ActiveHero(hero, _activeHeroEntity.Value!.HeroCivilizationBag, enemy.Entity, enemy.CivilizationBag));
        TerminaApplicationContext.SetState(GameState.TryAttackEnemy);
    }

    public void OnOpen()
    {
        _showBtnLabels = true;
        _enemiesIndexator.Reset();
        _enemies.Clear();

        var activeHero = _activeHeroEntity.Value!.Hero!;

        foreach (var bag in _civilizationInterfaceEntity.Value!.CivilizationBags)
        {
            if (bag != _civilizationInterfaceEntity.Value!.ActiveCivilization)
            {
                foreach (var hero in bag.CivilizationModel.Heroes)
                    if (activeHero.DamageAreaTexture.IntersectsPixelPerfect(hero.Texture))
                        _enemies.Add((hero, bag));

                foreach (var tower in bag.CivilizationModel.Towers)
                    if (activeHero.DamageAreaTexture.IntersectsPixelPerfect(tower.Texture))
                        _enemies.Add((tower, bag));
            }
        }

        if (_enemies.Count == 0)
        {
            var aviableHeroes = TerminaApplicationContext.Entities.GetEntity<AviableHeroes>().Value!;
            if (aviableHeroes.IsWalked(activeHero))
                aviableHeroes.Remove(activeHero);

            TerminaApplicationContext.SetState(aviableHeroes.Heroes.Count == 0
                ? GameState.CivilizationMenu
                : GameState.CivilizationAttack);
        }
        else
        {
            OnIndexInHandler(_enemies[0]);
        }
    }

    public void OnExit()
    {
        if (_enemiesIndexator.TryGetCurrentValue(out (EntityBase Entity, CivilizationBag CivilizationBag) entity))
        {
            OnIndexOutHandler(entity);
        }
    }

    public override void Initialize(TerminaApplicationContext context)
    {
        base.Initialize(context);
        var canvas = context.GetCanvasRequired();

        _civilizationInterfaceEntity = context.Entities.GetEntity<CivilizationsInterface>();
        _activeHeroEntity = context.Entities.GetEntity<ActiveHero>();
        _mapNodeEntity = context.Entities.GetEntity<MapNode>();

        InitializeBtnLabels(canvas);
        InitializeIndexator();
    }

    private void InitializeIndexator()
    {
        _enemiesIndexator = new Indexator<(EntityBase, CivilizationBag)>(_enemies);

        _enemiesIndexator.OnIndexIn += OnIndexInHandler;
        _enemiesIndexator.OnIndexOut += OnIndexOutHandler;
    }

    private void OnIndexInHandler((EntityBase Entity, CivilizationBag CivilizationBag) entity)
    {
        _enemyBgColor = entity.Entity.BackgroundColor;
        entity.Entity.BackgroundColor = ConsoleColor.White;
    }

    private void OnIndexOutHandler((EntityBase Entity, CivilizationBag CivilizationBag) entity)
    {
        entity.Entity.BackgroundColor = _enemyBgColor;
    }

    private void InitializeBtnLabels(Canvas canvas)
    {
        _btnLabelsNode = new ModelNode(new Texture(canvas.Width - GAP * 2, 1));

        var moveBtnLabelNode = new ModelNode(new Texture("[<] [>]"));
        var enterBtnLabelNode = new ModelNode(new Texture("[Enter]-attack"));
        var exitBtnLabelNode = new ModelNode(new Texture("[E]xit"));
        var viewModeBtnLabelNode = new ModelNode(_viewModeBtnLabelTexture);

        var leftNode = new ModelNode(new Texture(moveBtnLabelNode.Texture.Width + enterBtnLabelNode.Texture.Width + GAP, 1));
        leftNode.AddChild(moveBtnLabelNode);
        leftNode.AddChild(enterBtnLabelNode);
        leftNode.ApplyStyle(ModelNodeStyles.ButtonLabelsStyling);

        var rightNode = new ModelNode(new Texture(exitBtnLabelNode.Texture.Width + viewModeBtnLabelNode.Texture.Width + GAP, 1));
        rightNode.AddChild(exitBtnLabelNode);
        rightNode.AddChild(viewModeBtnLabelNode);
        rightNode.ApplyStyle(ModelNodeStyles.ButtonLabelsStyling);

        _btnLabelsNode.AddChild(leftNode);
        _btnLabelsNode.AddChild(rightNode);

        _btnLabelsNode.ApplyStyle(ModelNodeStyles.ButtonLabelsStyling);
        _btnLabelsNode.Style.X = GAP;
        _btnLabelsNode.Style.Y = canvas.Height - 1;

        moveBtnLabelNode.Texture.ZIndex = 20;
        enterBtnLabelNode.Texture.ZIndex = 20;
        exitBtnLabelNode.Texture.ZIndex = 20;
        viewModeBtnLabelNode.Texture.ZIndex = 20;

        moveBtnLabelNode.Style.Color = BTN_FG_COLOR;
        moveBtnLabelNode.Style.BackgroundColor = BTN_BG_COLOR;
        enterBtnLabelNode.Style.Color = BTN_FG_COLOR;
        enterBtnLabelNode.Style.BackgroundColor = BTN_BG_COLOR;
        exitBtnLabelNode.Style.Color = BTN_FG_COLOR;
        exitBtnLabelNode.Style.BackgroundColor = BTN_BG_COLOR;
        viewModeBtnLabelNode.Style.Color = BTN_FG_COLOR;
        viewModeBtnLabelNode.Style.BackgroundColor = BTN_BG_COLOR;

        _btnLabelsNode.UpdateStyleBFS();
    }
}