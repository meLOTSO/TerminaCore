using Game.Entities.Civilizations;
using TerminaCore.EntityCore;
using TerminaCore.TerminaApplicationCore.Abstract.GameBasicFunctional;
using TerminaCore.TerminaApplicationCore.Contexts;
using TerminaCore.TerminaApplicationCore.Extensions;

public class CivilizationEntitiesDrawEnvironment : TerminaEnvironmentBase, IDrawable
{
    private Entity<CivilizationsInterface> _civilizationsInterfaceEntity = null!;

    public void Draw(DrawContext context)
    {
        foreach (var bag in _civilizationsInterfaceEntity.Value!.CivilizationBags)
        {
            foreach (var tower in bag.CivilizationModel.Towers) context.Draw(tower.Texture);
            foreach (var hero in bag.CivilizationModel.Heroes) context.Draw(hero.Texture);
        }
    }

    public override void Initialize(TerminaApplicationContext context)
    {
        base.Initialize(context);

        _civilizationsInterfaceEntity = context.Entities.GetEntity<CivilizationsInterface>();
    }
}