using Game.Display;
using Game.Entities.Civilizations;
using Game.Textures;
using TerminaCore.DOMCore;
using TerminaCore.DOMCore.Enums;
using TerminaCore.DOMCore.Style;
using TerminaCore.EntityCore;
using TerminaCore.TerminaApplicationCore.Abstract;
using TerminaCore.TerminaApplicationCore.Abstract.GameBasicFunctional;
using TerminaCore.TerminaApplicationCore.Contexts;
using TerminaCore.TerminaApplicationCore.Extensions;
using TerminaCore.Graphics;

namespace Game.Environments;

public class CivilizationMenuEnvironment : TerminaEnvironmentBase, IControl, IDrawable, IOpenEnvironment
{
    private const ConsoleColor ACTIVE_BTN_FG_COLOR = ConsoleColor.Gray;
    private const ConsoleColor ACTIVE_BTN_BG_COLOR = ConsoleColor.Black;
    private const ConsoleColor DISABLE_BTN_BG_COLOR = ConsoleColor.DarkGray;

    private Entity<CivilizationsInterface> _civilizationsInterfaceEntity = null!;
    private Entity<MapNode> _mapNodeEntity = null!;
    private bool _showButtonsLabel = true;
    private bool _buttonAttackAvailable = true;
    private Texture _viewModeBtnLabelTexture = new Texture("[V]iew_mode", ConsoleColor.Gray, ConsoleColor.Black);
    private Texture _attackBtnLabelTexture = new Texture("[A]ttack", ConsoleColor.Gray, ConsoleColor.Black);
    private ModelNode _buttonLabelsNode { get; set; } = null!;

    public bool ButtonAttackAvailable
    {
        get => _buttonAttackAvailable;
        set
        {
            _buttonAttackAvailable = value;
            if (value)
                _attackBtnLabelTexture.BackgroundColor = ACTIVE_BTN_BG_COLOR;
            else
                _attackBtnLabelTexture.BackgroundColor = DISABLE_BTN_BG_COLOR;
        }
    }

    public void OnKeyPress(ControlContext controlContext)
    {
        switch (controlContext.Key)
        {
            case ConsoleKey.A when _buttonAttackAvailable: TerminaApplicationContext.SetState(GameState.CivilizationAttack); break;
            case ConsoleKey.B: TerminaApplicationContext.SetState(GameState.CivilizationBuy); break;
            case ConsoleKey.N: NextCivilization(); break;
            case ConsoleKey.E when controlContext.Modifiers.HasFlag(ConsoleModifiers.Control): ExitGame(); break;
            case ConsoleKey.V: ViewMode(); break;
        }
    }

    private void NextCivilization()
    {
        ButtonAttackAvailable = true;
        _civilizationsInterfaceEntity.Value!.NextCivilization();
    }

    private void ExitGame()
    {
        TerminaApplicationContext.SetState(GameState.Menu);
    }

    private void ViewMode()
    {
        _showButtonsLabel = !_showButtonsLabel;
    }

    public void Draw(DrawContext context)
    {
        _mapNodeEntity.Value!.Map.ForEachBFS(node => context.Draw(node.Texture));
        if (_showButtonsLabel)
            _buttonLabelsNode.ForEachBFS(node => context.Draw(node.Texture));
        context.Draw(_viewModeBtnLabelTexture);
    }

    public override void Initialize(TerminaApplicationContext context)
    {
        base.Initialize(context);
        var canvas = context.GetCanvasRequired();

        _civilizationsInterfaceEntity = context.Entities.GetEntity<CivilizationsInterface>();
        _mapNodeEntity = context.Entities.GetEntity<MapNode>();

        InitializeButtonsMenuModel(canvas);
    }

    public void OnOpen()
    {
        _showButtonsLabel = true;
        TestAttackAvailableOnOpen();
    }

    private void TestAttackAvailableOnOpen()
    {
        var availableHeroes = TerminaApplicationContext.Entities.GetEntity<AviableHeroes>().Value!;
        ButtonAttackAvailable = availableHeroes.Heroes.Count > 0;
    }

    private void InitializeButtonsMenuModel(Canvas canvas)
    {
        _buttonLabelsNode = new ModelNode(new Texture(canvas.Width, 1));
        const int GAP = 4;

        var attackBtnLabel = new ModelNode(_attackBtnLabelTexture);
        var buildBtnLabel = new ModelNode(new Texture("[B]uy", ConsoleColor.Gray, ConsoleColor.Black));
        var nextBtnLabel = new ModelNode(new Texture("[N]ext", ConsoleColor.Gray, ConsoleColor.Black));
        var exitBtnLabel = new ModelNode(new Texture("[CTRL+E]xit_game", ConsoleColor.Gray, ConsoleColor.Black));
        var viewModeBtnLabel = new ModelNode(_viewModeBtnLabelTexture);

        var leftPart = new ModelNode(new Texture(attackBtnLabel.Texture.Width + buildBtnLabel.Texture.Width + nextBtnLabel.Texture.Width + 2 * GAP, 1));
        var rightPart = new ModelNode(new Texture(exitBtnLabel.Texture.Width + viewModeBtnLabel.Texture.Width + GAP, 1));

        leftPart.AddChild(attackBtnLabel);
        leftPart.AddChild(buildBtnLabel);
        leftPart.AddChild(nextBtnLabel);

        rightPart.AddChild(exitBtnLabel);
        rightPart.AddChild(viewModeBtnLabel);

        _buttonLabelsNode.AddChild(leftPart);
        _buttonLabelsNode.AddChild(rightPart);

        _buttonLabelsNode.ApplyStyle(ModelNodeStyles.ButtonLabelsStyling);
        _buttonLabelsNode.Style.Y = canvas.Height - 1;

        leftPart.ApplyStyle(ModelNodeStyles.ButtonLabelsStyling);
        leftPart.Style.X = GAP;

        rightPart.ApplyStyle(ModelNodeStyles.ButtonLabelsStyling);
        rightPart.Style.X = -GAP;

        _buttonLabelsNode.UpdateStyleBFS();
    }
}