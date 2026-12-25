namespace TerminaCore.TerminaApplicationCore.Abstract;

public interface IExitEnvironment : ITerminaEnvironment
{
    public void OnExit();
}