using TerminaCore.DOMCore;
using TerminaCore.TerminaApplicationCore;
using TerminaCore.TerminaApplicationCore.Contexts;
using TerminaCore.Graphics;
using TerminaCore.ServiceCore.Abstract;

namespace TerminaCore.TerminaApplicationCore.Extensions;

public static class DOMServiceExtensions
{
    public static IServiceCollection AddDOMModel(this IServiceCollection services, Func<TerminaCore.ServiceCore.Abstract.IServiceProvider, Canvas> canvasFactory)
    {
        ArgumentNullException.ThrowIfNull(canvasFactory);

        services.AddSingleton<ModelTree>(services => new ModelTree(canvasFactory.Invoke(services)));
        return services;
    }

    public static TerminaApplication UseDOMModel(this TerminaApplication terminaApplication)
    {
        var dom = terminaApplication.Services.GetService<ModelTree>();

        if (dom is null)
            throw new Exception("Сервис 'ModelTree' не был добавлен. Воспользуйтесь AddDOMModel.");

        terminaApplication.BeforeDraw += dom.Update;

        return terminaApplication;
    }

    public static ModelTree GetDOM(this TerminaApplicationContext context)
    {
        return context.Services.GetServiceRequired<ModelTree>();
    }

    public static ModelNode? GetNodeById(this TerminaApplicationContext context, string id)
    {
        var dom = context.Services.GetServiceRequired<ModelTree>();
        return dom.GetNodeById(id);
    }

    public static List<ModelNode> GetNodeByClass(this TerminaApplicationContext context, string className)
    {
        var dom = context.Services.GetServiceRequired<ModelTree>();
        return dom.GetNodeByClass(className);
    }

    public static ModelNode? GetFirstNode(this TerminaApplicationContext context, Predicate<ModelNode> predicate)
    {
        var dom = context.Services.GetServiceRequired<ModelTree>();
        return dom.First(predicate);
    }

    public static bool TryGetFirstNode(this TerminaApplicationContext context, Predicate<ModelNode> predicate, out ModelNode? outNode)
    {
        var dom = context.Services.GetServiceRequired<ModelTree>();
        return dom.TryFirst(predicate, out outNode);
    }

    public static List<ModelNode> NodesWhere(this TerminaApplicationContext context, Predicate<ModelNode> predicate)
    {
        var dom = context.Services.GetServiceRequired<ModelTree>();
        return dom.Where(predicate);
    }

    public static List<T> SelectNodes<T>(this TerminaApplicationContext context, Func<ModelNode, T> func)
    {
        var dom = context.Services.GetServiceRequired<ModelTree>();
        return dom.Select(func);
    }
}