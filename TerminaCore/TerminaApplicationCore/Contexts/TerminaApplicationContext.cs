using TerminaCore.EntityCore.Abstract;

namespace TerminaCore.TerminaApplicationCore.Contexts;

public class TerminaApplicationContext : TerminaApplicationCore.Abstract.ContextBase
{
    public int DeltaTimeMS => TerminaApplication.TargetDeltaTimeMS;
    public float DeltaTimeSeconds => TerminaApplication.DeltaTimeSeconds;
    public IEntityProvider Entities => TerminaApplication.Entities;

    public TerminaApplicationContext(TerminaApplication terminaApplication) : base(terminaApplication)
    {
    }

    public void Stop() => TerminaApplication.Stop();
}