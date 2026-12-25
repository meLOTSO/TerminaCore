using Game.Entities.Civilizations.Enums;
using Game.Textures;
using TerminaCore.DOMCore;
using TerminaCore.DOMCore.Enums;
using TerminaCore.EntityCore;
using TerminaCore.TerminaApplicationCore.Abstract;
using TerminaCore.TerminaApplicationCore.Abstract.GameBasicFunctional;
using TerminaCore.TerminaApplicationCore.Contexts;
using TerminaCore.TerminaApplicationCore.Extensions;
using TerminaCore.Graphics;

public class CivilizationWinEnvironment : TerminaEnvironmentBase, IDrawable, IControl, IOpenEnvironment
{
    private Entity<CivilizationWinInfo> _civilizationWinInfoEntity = null!;
    private Entity<MapNode> _mapNodeEntity = null!;
    private Texture _enterBtnLabelTexture = new Texture("[Enter]", ConsoleColor.Gray, ConsoleColor.Black);
    private ModelNode _window = null!;
    private Texture _kingTexture = new Texture(20, 10);
    private Texture _civTypeTexture = new Texture(40, 1) { ForegroundColor = ConsoleColor.Gray };
    private Texture _civNameTexture = new Texture(40, 1) { ForegroundColor = ConsoleColor.Gray };
    private Texture _winLabelTexture = new Texture("ПОБЕДИЛА ЦИВИЛИЗАЦИЯ:") { ForegroundColor = ConsoleColor.Gray };

    public void Draw(DrawContext context)
    {
        _mapNodeEntity.Value!.Map.ForEachBFS(node => context.Draw(node.Texture));
        _window.ForEachBFS(node => context.Draw(node.Texture));
        context.Draw(_enterBtnLabelTexture);
    }

    public void OnKeyPress(ControlContext controlContext)
    {
        if (controlContext.Key == ConsoleKey.Enter)
        {
            TerminaApplicationContext.SetState(GameState.Menu);
        }
    }

    public void OnOpen()
    {
        var bag = _civilizationWinInfoEntity.Value!.CivilizationBag;

        EntityTextures.CivilizationHeroTextures[bag.CivilizationModel.CivilizationType][HeroType.King].Buffer.CopyTo(_kingTexture.Buffer.AsSpan());
        _kingTexture.ForegroundColor = _civilizationWinInfoEntity.Value!.CivilizationBag.CivilizationColor;

        _civTypeTexture.WriteToBuffer(bag.CivilizationModel.CivilizationType.ToString());
        _civNameTexture.WriteToBuffer(bag.CivilizationName);
    }

    public override void Initialize(TerminaApplicationContext context)
    {
        base.Initialize(context);
        var canvas = context.GetCanvasRequired();

        _mapNodeEntity = context.Entities.GetEntity<MapNode>();
        _civilizationWinInfoEntity = context.Entities.GetEntity<CivilizationWinInfo>();

        _enterBtnLabelTexture.X = canvas.Width - 4 - _enterBtnLabelTexture.Width;
        _enterBtnLabelTexture.Y = canvas.Height - 1;

        InitializeWindowNode(canvas);
    }

    private void InitializeWindowNode(Canvas canvas)
    {
        const int GAP = 4;

        _window = new ModelNode(new Texture(canvas.Width, canvas.Height));
        var window = new ModelNode(new Texture(_window.Texture.Width - GAP * 2, _window.Texture.Height - GAP * 2) { IgnoreSet = [] });
        var winLabelNode = new ModelNode(_winLabelTexture);
        var kingNode = new ModelNode(_kingTexture);
        var civTypeNode = new ModelNode(_civTypeTexture);
        var civNameNode = new ModelNode(_civNameTexture);

        _window.AddChild(window);
        window.AddChild(winLabelNode);
        window.AddChild(kingNode);
        window.AddChild(civTypeNode);
        window.AddChild(civNameNode);

        _window.ApplyStyle(style =>
        {
            style.Display = Display.Flex;
            style.FlexPath = FlexPath.FlexColumn;
            style.FlexPosition = FlexPosition.Center;
            style.JustifyContent = FlexPosition.Center;
        });

        window.ApplyStyle(style =>
        {
            style.Display = Display.Flex;
            style.FlexPath = FlexPath.FlexColumn;
            style.FlexPosition = FlexPosition.Center;
            style.JustifyContent = FlexPosition.SpaceAround;
            style.BackgroundColor = ConsoleColor.Black;
        });

        winLabelNode.Texture.ZIndex = 10;
        kingNode.Texture.ZIndex = 10;
        civTypeNode.Texture.ZIndex = 10;
        civNameNode.Texture.ZIndex = 10;

        _window.UpdateStyleBFS();
    }
}