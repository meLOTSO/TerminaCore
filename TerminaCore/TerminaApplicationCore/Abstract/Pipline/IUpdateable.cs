namespace TerminaCore.TerminaApplicationCore.Abstract.Pipline;

public interface IUpdateable : ITerminaEnvironment
{
    public void Update(TerminaApplicationCore.Contexts.UpdateContext context);
}
