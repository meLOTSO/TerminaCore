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
    private bool _showButtonsLabel = true;
    private Texture _viewModeBtnLabel = new Texture("[V]iew_mode", ConsoleColor.Gray, ConsoleColor.Black);

    public Entity<MapNode> MapNodeEntity { get; private set; } = null!;
    public Entity<CivilizationsInterface> CivilizationsInterfaceEntity { get; private set; } = null!;
    public ModelNode ButtonLabelsMenu { get; set; } = null!;

    public void OnKeyPress(ControlContext controlContext)
    {
        switch (controlContext.Key)
        {
            case ConsoleKey.A: GameContext.SetState(GameState.CivilizationAttack); break;
            case ConsoleKey.B: GameContext.SetState(GameState.CivilizationBuild); break;
            case ConsoleKey.N: NextCivilization(); break;
            case ConsoleKey.E: ExitGame(); break;
            case ConsoleKey.V: ViewMode(); break;
        }
    }

    private void NextCivilization()
    {
        CivilizationsInterfaceEntity.Value!.NextCivilization();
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
        MapNodeEntity.Value!.Map.ForEachBFS(node => context.Draw(node.Texture));
        if (_showButtonsLabel)
            ButtonLabelsMenu.ForEachBFS(node => context.Draw(node.Texture));
        context.Draw(_viewModeBtnLabel);
    }

    public override void Initialize(GameContext context)
    {
        base.Initialize(context);
        var canvas = context.GetCanvasRequired();

        InitializeCivilizationInterfaceEntity(context);
        InitializeMapNodeEntity(context);
        InitializeButtonsMenuModel(canvas);
    }

    private void InitializeCivilizationInterfaceEntity(GameContext context)
    {
        CivilizationsInterfaceEntity = context.Entities.GetEntity<CivilizationsInterface>();
    }

    private void InitializeMapNodeEntity(GameContext context)
    {
        MapNodeEntity = context.Entities.GetEntity<MapNode>();
    }

    private void InitializeButtonsMenuModel(Canvas canvas)
    {
        ButtonLabelsMenu = new ModelNode(new Texture(canvas.Width, 1, ' ', null, ConsoleColor.Black) { IgnoreSet = [] });
        const int GAP = 4;

        var attackBtnLabel = new ModelNode(new Texture("[A]ttack", ConsoleColor.Gray));
        var buildBtnLabel = new ModelNode(new Texture("[B]uild", ConsoleColor.Gray));
        var nextBtnLabel = new ModelNode(new Texture("[N]ext", ConsoleColor.Gray));
        var exitBtnLabel = new ModelNode(new Texture("[E]xit", ConsoleColor.Gray));
        var viewModeBtnLabel = new ModelNode(_viewModeBtnLabel);

        var leftPart = new ModelNode(new Texture(attackBtnLabel.Texture.Width + buildBtnLabel.Texture.Width + nextBtnLabel.Texture.Width + 2 * GAP, 1));
        var rightPart = new ModelNode(new Texture(exitBtnLabel.Texture.Width + viewModeBtnLabel.Texture.Width + GAP, 1));

        leftPart.AddChild(attackBtnLabel);
        leftPart.AddChild(buildBtnLabel);
        leftPart.AddChild(nextBtnLabel);

        rightPart.AddChild(exitBtnLabel);
        rightPart.AddChild(viewModeBtnLabel);

        ButtonLabelsMenu.AddChild(leftPart);
        ButtonLabelsMenu.AddChild(rightPart);

        ButtonLabelsMenu.Style.Y = canvas.Height - 1;
        ButtonLabelsMenu.Style.Display = TerminaCore.DOMCore.Enums.Display.Flex;
        ButtonLabelsMenu.Style.FlexPath = FlexPath.FlexRow;
        ButtonLabelsMenu.Style.JustifyContent = FlexPosition.SpaceBetween;

        leftPart.Style.Display = TerminaCore.DOMCore.Enums.Display.Flex;
        leftPart.Style.FlexPath = FlexPath.FlexRow;
        leftPart.Style.JustifyContent = FlexPosition.SpaceBetween;
        leftPart.Style.X = GAP;

        rightPart.Style.Display = TerminaCore.DOMCore.Enums.Display.Flex;
        rightPart.Style.FlexPath = FlexPath.FlexRow;
        rightPart.Style.JustifyContent = FlexPosition.SpaceBetween;
        rightPart.Style.X = -GAP;

        ButtonLabelsMenu.UpdateStyleBFS();
    }
}