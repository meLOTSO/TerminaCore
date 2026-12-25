using TerminaCore.TerminaApplicationCore.Abstract;

namespace TerminaCore.TerminaApplicationCore.Contexts;

public class UpdateContext : ContextBase
{
    public float DeltaTime => TerminaApplication.DeltaTimeSeconds;

    public UpdateContext(TerminaApplication terminaApplication) : base(terminaApplication)
    {
    }
}