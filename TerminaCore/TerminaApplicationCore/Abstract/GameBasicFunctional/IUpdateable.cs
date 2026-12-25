namespace TerminaCore.TerminaApplicationCore.Abstract.GameBasicFunctional;

public interface IUpdateable : ITerminaEnvironment
{
    public void Update(TerminaApplicationCore.Contexts.UpdateContext context);
}
