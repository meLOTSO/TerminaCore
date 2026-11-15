using Game.Entities.Civilizations;
using TerminaCore.DOMCore;
using TerminaCore.EntityCore;
using TerminaCore.GameCore.Abstract.GameBasicFunctional;
using TerminaCore.GameCore.Contexts;
using TerminaCore.GameCore.Extensions;
using TerminaCore.Graphics;

public class CivilizationsBankEnvironment : GameEnvironmentBase, IDrawable, IControl
{
    public Entity<CivilizationsInterface> CivilizationInterfaceEntity { get; set; } = null!;
    public ModelNode CivilizationInfo { get; set; } = null!;

    public void Draw(DrawContext context)
    {

    }

    public void OnKeyPress(ControlContext controlContext)
    {

    }

    public override void Initialize(GameContext context)
    {
        base.Initialize(context);

        var canvas = context.GetCanvasRequired();

        CivilizationInterfaceEntity = context.Entities.GetEntity<CivilizationsInterface>();
        CivilizationInterfaceEntity.OnValueChanged += (civInterface) => UpdateBankInfo();

        CivilizationInfo = new ModelNode(new Texture(canvas.Width, 4, ' ', null, ConsoleColor.Black));
        CivilizationInfo.Texture.IgnoreSet.Clear();
    }

    public void UpdateBankInfo()
    {
        foreach (var c in CivilizationInfo.Childs)
        {
            CivilizationInfo.RemoveChild(c);
        }
        foreach (var civBag in this.CivilizationInterfaceEntity.Value!.CivilizationBags)
        {
            var civInfoNode = new ModelNode(new Texture($"[{civBag.CivilizationModel.CivilizationType}] {civBag.CivilizationName}: "));
            var civBankNode = new ModelNode(civBag.CivilizationModel.BankCore.Texture);
            var civBankIntentionNode = new ModelNode(civBag.CivilizationModel.BankCore.IntentionTexture);

        }
    }
}