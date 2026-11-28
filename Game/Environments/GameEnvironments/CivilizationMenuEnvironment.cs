using Game.Display;
using Game.Entities.Civilizations;
using Game.Textures;
using TerminaCore.DOMCore;
using TerminaCore.DOMCore.Enums;
using TerminaCore.DOMCore.Style;
using TerminaCore.EntityCore;
using TerminaCore.GameCore.Abstract.GameBasicFunctional;
using TerminaCore.GameCore.Contexts;
using TerminaCore.GameCore.Extensions;
using TerminaCore.Graphics;

namespace Game.Environments;

public class CivilizationMenuEnvironment : GameEnvironmentBase, IControl, IDrawable
{
    private Entity<CivilizationsInterface> _civilizationsInterfaceEntity = null!;
    private Entity<MapNode> _mapNodeEntity = null!;
    private bool _showButtonsLabel = true;
    private Texture _viewModeBtnLabelTexture = new Texture("[V]iew_mode", ConsoleColor.Gray, ConsoleColor.Black);
    private ModelNode _buttonLabelsNode { get; set; } = null!;

    public void OnKeyPress(ControlContext controlContext)
    {
        switch (controlContext.Key)
        {
            case ConsoleKey.A: GameContext.SetState(GameState.CivilizationAttack); break;
            case ConsoleKey.B: GameContext.SetState(GameState.CivilizationBuy); break;
            case ConsoleKey.N: NextCivilization(); break;
            case ConsoleKey.E when controlContext.Modifiers.HasFlag(ConsoleModifiers.Control): ExitGame(); break;
            case ConsoleKey.V: ViewMode(); break;
        }
    }

    private void NextCivilization()
    {
        _civilizationsInterfaceEntity.Value!.NextCivilization();
    }

    private void ExitGame()
    {
        GameContext.SetState(GameState.Menu);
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

    public override void Initialize(GameContext context)
    {
        base.Initialize(context);
        var canvas = context.GetCanvasRequired();

        _civilizationsInterfaceEntity = context.Entities.GetEntity<CivilizationsInterface>();
        _mapNodeEntity = context.Entities.GetEntity<MapNode>();

        InitializeButtonsMenuModel(canvas);
    }

    private void InitializeButtonsMenuModel(Canvas canvas)
    {
        _buttonLabelsNode = new ModelNode(new Texture(canvas.Width, 1));
        const int GAP = 4;

        var attackBtnLabel = new ModelNode(new Texture("[A]ttack", ConsoleColor.Gray, ConsoleColor.Black));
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