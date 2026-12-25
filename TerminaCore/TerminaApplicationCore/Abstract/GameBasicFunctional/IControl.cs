namespace TerminaCore.TerminaApplicationCore.Abstract.GameBasicFunctional;

public interface IControl : ITerminaEnvironment
{
    public void OnKeyPress(TerminaApplicationCore.Contexts.ControlContext controlContext);
}