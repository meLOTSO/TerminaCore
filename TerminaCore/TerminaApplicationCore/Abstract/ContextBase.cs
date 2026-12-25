namespace TerminaCore.TerminaApplicationCore.Abstract;

public abstract class ContextBase
{
    protected readonly TerminaApplication TerminaApplication;

    public ServiceCore.Abstract.IServiceProvider Services => TerminaApplication.Services;

    public ContextBase(TerminaApplication terminaApplication)
    {
        TerminaApplication = terminaApplication;
    }
}