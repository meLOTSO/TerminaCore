using TerminaCore.EntityCore;
using TerminaCore.EntityCore.Abstract;
using TerminaCore.TerminaApplicationCore.Abstract.GameBasicFunctional;
using TerminaCore.TerminaApplicationCore.Abstract;
using TerminaCore.TerminaApplicationCore.Delegates;
using TerminaCore.ServiceCore;
using TerminaCore.ServiceCore.Abstract;
using TerminaCore.TerminaApplicationCore.Enums;

namespace TerminaCore.TerminaApplicationCore.Builder;

public class TerminaApplicationBuilder : TerminaApplicationPipelineBase
{
    private readonly Dictionary<Type, Func<object>> _environmentFactories = new(); // object Factory(GameContext context)
    private readonly Dictionary<Type, SceneFunctions> _environmentGameFunctions = new(); // object Factory(GameContext context)
    private readonly ServiceCollection _services = new(); // сервисы
    private readonly EntityCollection _entitiesCollection = new(); // мониторинг сущностей

    public IServiceCollection Services => _services;
    public IEntityCollection Entities => _entitiesCollection;

    // игровые функции
    public List<UpdateDelegate> Updates { get => UpdateCollection; set => UpdateCollection = value; }
    public List<OnKeyPressDelegate> OnKeyPresses { get => OnKeyPressCollection; set => OnKeyPressCollection = value; }
    public List<DrawDelegate> Draws { get => DrawCollection; set => DrawCollection = value; }

    // Создание фабрики для сущности
    public TerminaApplicationBuilder UseGameEnvironment<T>(SceneFunctions sceneFunctions = SceneFunctions.All) where T : class, ITerminaEnvironment, new()
    {
        _environmentFactories.Add(typeof(T), () => new T());
        _environmentGameFunctions.Add(typeof(T), sceneFunctions);
        return this;
    }

    // регистрация игровых функций сущности
    private static void RegisterEnvitonmentFunctions(TerminaApplication terminaApplication, object entity, SceneFunctions sceneFunctions)
    {
        if (sceneFunctions.HasFlag(SceneFunctions.Update) && entity is IUpdateable u) terminaApplication.UpdateCollection.Add(u.Update);
        if (sceneFunctions.HasFlag(SceneFunctions.OnKeyPress) && entity is IControl c) terminaApplication.OnKeyPressCollection.Add(c.OnKeyPress);
        if (sceneFunctions.HasFlag(SceneFunctions.Draw) && entity is IDrawable d) terminaApplication.DrawCollection.Add(d.Draw);
    }

    public TerminaApplication Build()
    {
        var app = new TerminaApplication(this)
        {
            Services = _services.BuildServiceProvider(),
            Entities = _entitiesCollection.BuildEntityProvider()
        };

        List<object> environments = new(_environmentFactories.Count);
        foreach ((Type environmentType, Func<object> factory) in _environmentFactories)
        {
            object environment = factory.Invoke();
            RegisterEnvitonmentFunctions(app, environment, _environmentGameFunctions[environmentType]);
            app.Entities.TryReleaseEntity(environmentType, environment);
            environments.Add(environment);
        }
        foreach (object environment in environments)
        {
            if (environment is IInitializableEnvironment initializableEnvironment)
            {
                initializableEnvironment.Initialize(app.TerminaApplicationContext);
            }
        }

        app.AfterStop += () =>
        {
            foreach (var env in environments)
            {
                if (env is IDisposable disposable)
                    disposable.Dispose();
            }
        };

        return app;
    }
}