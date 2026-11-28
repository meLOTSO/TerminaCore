using Game.Entities.Civilizations;
using TerminaCore.EntityCore;
using TerminaCore.GameCore.Abstract.GameBasicFunctional;
using TerminaCore.GameCore.Contexts;
using TerminaCore.GameCore.Extensions;

public class CivilizationEntitiesDrawEnvironment : GameEnvironmentBase, IDrawable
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

    public override void Initialize(GameContext context)
    {
        base.Initialize(context);

        _civilizationsInterfaceEntity = context.Entities.GetEntity<CivilizationsInterface>();
    }
}