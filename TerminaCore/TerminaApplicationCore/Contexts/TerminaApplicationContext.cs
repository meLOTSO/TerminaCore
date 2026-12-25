using TerminaCore.EntityCore.Abstract;

namespace TerminaCore.TerminaApplicationCore.Contexts;

public class TerminaApplicationContext : TerminaApplicationCore.Abstract.ContextBase
{
    public int DeltaTimeMS => GameApplication.TargetDeltaTimeMS;
    public float DeltaTimeSeconds => GameApplication.DeltaTimeSeconds;
    public IEntityProvider Entities => GameApplication.Entities;

    public TerminaApplicationContext(TerminaApplication gameApplication) : base(gameApplication)
    {
    }

    public void Stop() => GameApplication.Stop();
}