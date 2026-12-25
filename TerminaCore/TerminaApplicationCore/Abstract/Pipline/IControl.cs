namespace TerminaCore.TerminaApplicationCore.Abstract.Pipline;

public interface IControl : ITerminaEnvironment
{
    public void OnKeyPress(TerminaApplicationCore.Contexts.ControlContext controlContext);
}