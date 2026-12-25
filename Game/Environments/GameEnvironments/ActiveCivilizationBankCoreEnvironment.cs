using Game.Entities.Abstract;
using Game.Entities.Civilizations;
using TerminaCore.DOMCore;
using TerminaCore.DOMCore.Enums;
using TerminaCore.DOMCore.Style;
using TerminaCore.EntityCore;
using TerminaCore.TerminaApplicationCore.Abstract;
using TerminaCore.TerminaApplicationCore.Abstract.GameBasicFunctional;
using TerminaCore.TerminaApplicationCore.Builder;
using TerminaCore.TerminaApplicationCore.Contexts;
using TerminaCore.TerminaApplicationCore.Extensions;
using TerminaCore.Graphics;
using TerminaCore.StateCore;

public class ActiveCivilizationBankCoreEnvironment : TerminaEnvironmentBase, IDrawable, IOpenEnvironment, IControl
{
    private const int CIV_TYPE_LENGTH = 10;
    private const int CIV_NAME_LENGTH = 20;
    private const int GAP = 4;
    private bool _show = true;

    public Entity<CivilizationsInterface> _civilizationInterfaceEntity { get; set; } = null!;
    private CivilizationBag _activeCivilizationBag;
    private Texture _bankBgTexture = null!;
    private Texture _civType = null!;
    private Texture _civName = null!;
    private CivilizationsInterface? _prevCivInterface = null;

    public void Draw(DrawContext context)
    {
        if (!_show) return;

        context.Draw(_bankBgTexture);
        context.Draw(_civType);
        context.Draw(_civName);
        context.Draw(_activeCivilizationBag.CivilizationModel.BankCore.Texture);
        if (_activeCivilizationBag.CivilizationModel.BankCore.IsIntention)
            context.Draw(_activeCivilizationBag.CivilizationModel.BankCore.IntentionTexture);
    }

    public void OnKeyPress(ControlContext controlContext)
    {
        if (controlContext.Key == ConsoleKey.V && TerminaApplicationContext.Services.GetStateContext<GameState>()!.CurrentState != GameState.CivilizationBuy)
        {
            _show = !_show;
        }
    }

    public override void Initialize(TerminaApplicationContext context)
    {
        base.Initialize(context);

        if (_civilizationInterfaceEntity is not null)
            _civilizationInterfaceEntity.OnValueChanged -= OnCivilizationInterfaceChangeHandler;

        _civilizationInterfaceEntity = context.Entities.GetEntity<CivilizationsInterface>();
        _civilizationInterfaceEntity.OnValueChanged += OnCivilizationInterfaceChangeHandler;
    }

    private void OnCivilizationInterfaceChangeHandler(CivilizationsInterface? civInter)
    {
        if (_prevCivInterface is not null)
            _prevCivInterface.OnCivilizationChange -= OnCivilizationChangeHandler;

        _prevCivInterface = civInter;

        if (civInter is null || civInter.CivilizationBags.Count == 0) return;
        InitializeBankCore();
        civInter.OnCivilizationChange += OnCivilizationChangeHandler;
    }

    public void OnOpen()
    {
        ResetInfo();
    }

    private void ResetInfo()
    {
        _show = true;
        _activeCivilizationBag = _civilizationInterfaceEntity.Value!.ActiveCivilization;
        _civName.WriteToBuffer(_activeCivilizationBag.CivilizationName);
        _civType.WriteToBuffer($"[{_activeCivilizationBag.CivilizationModel.CivilizationType.ToString()}]");

        var bankCore = _activeCivilizationBag.CivilizationModel.BankCore;
        bankCore.Texture.X = 0;
        bankCore.Texture.Y = 1;
        bankCore.Texture.ZIndex = 21;

        bankCore.IntentionTexture.X = bankCore.Texture.Width + 1;
        bankCore.IntentionTexture.Y = 1;
        bankCore.IntentionTexture.ZIndex = 21;
    }

    private void InitializeBankCore()
    {
        _civType = new Texture(CIV_TYPE_LENGTH + 2, 1);
        _civName = new Texture(CIV_NAME_LENGTH, 1);
        _activeCivilizationBag = _civilizationInterfaceEntity.Value!.ActiveCivilization;
        _bankBgTexture = new Texture(Math.Max(CIV_TYPE_LENGTH + CIV_NAME_LENGTH + 1, _activeCivilizationBag.CivilizationModel.BankCore.Texture.Width + _activeCivilizationBag.CivilizationModel.BankCore.IntentionTexture.Width + 1), 2, ' ') { IgnoreSet = [] };

        var civTypeNode = new ModelNode(_civType);
        var civNameNode = new ModelNode(_civName);
        var sumNode = new ModelNode(_activeCivilizationBag.CivilizationModel.BankCore.Texture);
        var intentionNode = new ModelNode(_activeCivilizationBag.CivilizationModel.BankCore.IntentionTexture);
        var bankNode = new ModelNode(_bankBgTexture);

        var topNode = new ModelNode(new Texture(_bankBgTexture.Width, 1));
        var bottomNode = new ModelNode(new Texture(_bankBgTexture.Width, 1));

        topNode.AddChild(civTypeNode);
        topNode.AddChild(civNameNode);
        bottomNode.AddChild(sumNode);
        bottomNode.AddChild(intentionNode);

        bankNode.AddChild(topNode);
        bankNode.AddChild(bottomNode);

        Action<StyleConfiguration> stConf = (style) =>
        {
            style.Display = Display.Flex;
            style.FlexPath = FlexPath.FlexRow;
            style.JustifyContent = FlexPosition.Start;
        };
        topNode.ApplyStyle(stConf);
        bottomNode.ApplyStyle(stConf);

        bankNode.ApplyStyle(style =>
        {
            style.Display = Display.Flex;
            style.FlexPath = FlexPath.FlexColumn;
            style.FlexPosition = FlexPosition.Start;
            style.BackgroundColor = ConsoleColor.Black;
            style.X = 0;
            style.Y = 0;
        });

        bankNode.Texture.ZIndex = 20;
        civTypeNode.Texture.ZIndex = 21;
        civNameNode.Texture.ZIndex = 21;
        sumNode.Texture.ZIndex = 21;
        intentionNode.Texture.ZIndex = 21;
        bankNode.Style.Color = ConsoleColor.Gray;
        civTypeNode.Style.Color = ConsoleColor.Gray;
        civNameNode.Style.Color = ConsoleColor.Gray;
        sumNode.Style.Color = ConsoleColor.Gray;
        intentionNode.Style.Color = ConsoleColor.Gray;

        bankNode.UpdateStyleBFS();
    }

    private void OnCivilizationChangeHandler((CivilizationBag Prev, CivilizationBag New) changeInfo)
    {
        changeInfo.Prev.CivilizationModel.BankCore.IntentionToSummarize(changeInfo.Prev.CivilizationModel.King.SummarizeValue);
        foreach (var tower in changeInfo.Prev.CivilizationModel.Towers)
        {
            if (tower.Tag is IBank bank)
            {
                changeInfo.Prev.CivilizationModel.BankCore.IntentionToSummarize(bank.SummarizeValue);
            }
        }
        changeInfo.Prev.CivilizationModel.BankCore.ApplyIntention();
        ResetInfo();
    }
}