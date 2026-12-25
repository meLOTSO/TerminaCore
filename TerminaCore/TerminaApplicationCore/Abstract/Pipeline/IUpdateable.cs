namespace TerminaCore.TerminaApplicationCore.Abstract.Pipeline;

public interface IUpdateable : ITerminaEnvironment
{
    public void Update(TerminaApplicationCore.Contexts.UpdateContext context);
}
