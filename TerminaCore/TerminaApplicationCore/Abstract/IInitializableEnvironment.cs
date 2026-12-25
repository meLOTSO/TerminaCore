using TerminaCore.TerminaApplicationCore.Contexts;

namespace TerminaCore.TerminaApplicationCore.Abstract;

public interface IInitializableEnvironment : ITerminaEnvironment
{
    public void Initialize(TerminaApplicationContext terminaApplicationContext);
}