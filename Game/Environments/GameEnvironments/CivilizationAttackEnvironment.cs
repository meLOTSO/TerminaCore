using Game.Entities.Civilizations;
using TerminaCore.DOMCore;
using TerminaCore.DOMCore.Enums;
using TerminaCore.EntityCore;
using TerminaCore.GameCore.Abstract.GameBasicFunctional;
using TerminaCore.GameCore.Contexts;
using TerminaCore.GameCore.Extensions;
using TerminaCore.Graphics;

public class CivilizationAttackEnvironment : GameEnvironmentBase, IDrawable, IControl
{
    private Texture _viewModeBtnLabel = new Texture("[V]iew_mode", ConsoleColor.Gray, ConsoleColor.Black);
    private bool _showBtnsLabels = true;
    private Entity<CivilizationsInterface> _civilizationInterfaceEntity = null!;
    private ModelNode _buttonLabelsMenuNode = null!;


    public void Draw(DrawContext context)
    {
        if (_showBtnsLabels)
            _buttonLabelsMenuNode.ForEachBFS(node => context.Draw(node.Texture));
        context.Draw(_viewModeBtnLabel);
    }

    public void OnKeyPress(ControlContext controlContext)
    {
        switch (controlContext.Key)
        {
            case ConsoleKey.S: GameContext.SetState(GameState.HeroStep); break;
            case ConsoleKey.E: GameContext.SetState(GameState.CivilizationMenu); break;
            case ConsoleKey.V: ViewMode(); break;
            default: SelectHero(controlContext); break;
        }
    }

    private void ViewMode()
    {
        _showBtnsLabels = !_showBtnsLabels;
    }

    private void SelectHero(ControlContext controlContext)
    {

    }

    public override void Initialize(GameContext context)
    {
        base.Initialize(context);
        var canvas = context.GetCanvasRequired();

        InitializeCivilizationInterfaceEntity(context);
        InitializeButtonLabelsMenu(canvas);
    }

    private void InitializeCivilizationInterfaceEntity(GameContext context)
    {
        _civilizationInterfaceEntity = context.Entities.GetEntity<CivilizationsInterface>();
    }

    private void InitializeButtonLabelsMenu(Canvas canvas)
    {
        _buttonLabelsMenuNode = new ModelNode(new Texture(canvas.Width, 1, ' ', null, ConsoleColor.Black) { IgnoreSet = [] });
        const int GAP = 4;

        var selectBtnLabel = new ModelNode(new Texture("[S]elect"));
        var exitBtnLabel = new ModelNode(new Texture("[E]xit]"));
        var viewModeBtnLabel = new ModelNode(_viewModeBtnLabel);

        var leftPart = new ModelNode(new Texture(selectBtnLabel.Texture.Width + exitBtnLabel.Texture.Width + GAP, 1));

        leftPart.AddChild(selectBtnLabel);
        leftPart.AddChild(exitBtnLabel);

        _buttonLabelsMenuNode.AddChild(leftPart);
        _buttonLabelsMenuNode.AddChild(viewModeBtnLabel);

        _buttonLabelsMenuNode.Style.Y = canvas.Height - 1;
        _buttonLabelsMenuNode.Style.Display = TerminaCore.DOMCore.Enums.Display.Flex;
        _buttonLabelsMenuNode.Style.FlexPath = FlexPath.FlexRow;
        _buttonLabelsMenuNode.Style.JustifyContent = FlexPosition.SpaceBetween;

        leftPart.Style.Display = Display.Flex;
        leftPart.Style.FlexPath = FlexPath.FlexRow;
        leftPart.Style.JustifyContent = FlexPosition.SpaceBetween;
        leftPart.Style.X = GAP;

        viewModeBtnLabel.Style.X = -GAP;

        _buttonLabelsMenuNode.UpdateStyleBFS();
    }
}