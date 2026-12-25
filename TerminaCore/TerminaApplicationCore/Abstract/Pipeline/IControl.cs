namespace TerminaCore.TerminaApplicationCore.Abstract.Pipeline;

public interface IControl : ITerminaEnvironment
{
    public void OnKeyPress(TerminaApplicationCore.Contexts.ControlContext controlContext);
}