using TerminaCore.TerminaApplicationCore.Abstract;

namespace TerminaCore.TerminaApplicationCore.Contexts;

public class UpdateContext : ContextBase
{
    public float DeltaTime => GameApplication.DeltaTimeSeconds;

    public UpdateContext(TerminaApplication gameApplication) : base(gameApplication)
    {
    }
}