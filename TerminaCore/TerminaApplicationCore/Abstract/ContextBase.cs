namespace TerminaCore.TerminaApplicationCore.Abstract;

public abstract class ContextBase
{
    protected readonly TerminaApplication GameApplication;

    public ServiceCore.Abstract.IServiceProvider Services => GameApplication.Services;

    public ContextBase(TerminaApplication gameApplication)
    {
        GameApplication = gameApplication;
    }
}