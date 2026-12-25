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
    public TerminaApplicationBuilder UseGameEnvironment<T>(SceneFunctions gameFunctions = SceneFunctions.All) where T : class, ITerminaEnvironment, new()
    {
        _environmentFactories.Add(typeof(T), () => new T());
        _environmentGameFunctions.Add(typeof(T), gameFunctions);
        return this;
    }

    // регистрация игровых функций сущности
    private static void RegisterEnvitonmentFunctions(TerminaApplication gameApplication, object entity, SceneFunctions gameFunctions)
    {
        if (gameFunctions.HasFlag(SceneFunctions.Update) && entity is IUpdateable u) gameApplication.UpdateCollection.Add(u.Update);
        if (gameFunctions.HasFlag(SceneFunctions.OnKeyPress) && entity is IControl c) gameApplication.OnKeyPressCollection.Add(c.OnKeyPress);
        if (gameFunctions.HasFlag(SceneFunctions.Draw) && entity is IDrawable d) gameApplication.DrawCollection.Add(d.Draw);
    }

    public TerminaApplication Build()
    {
        var game = new TerminaApplication(this)
        {
            Services = _services.BuildServiceProvider(),
            Entities = _entitiesCollection.BuildEntityProvider()
        };

        List<object> environments = new(_environmentFactories.Count);
        foreach ((Type environmentType, Func<object> factory) in _environmentFactories)
        {
            object environment = factory.Invoke();
            RegisterEnvitonmentFunctions(game, environment, _environmentGameFunctions[environmentType]);
            game.Entities.TryReleaseEntity(environmentType, environment);
            environments.Add(environment);
        }
        foreach (object environment in environments)
        {
            if (environment is IInitializableEnvironment initializableEnvironment)
            {
                initializableEnvironment.Initialize(game.GameContext);
            }
        }

        game.AfterStop += () =>
        {
            foreach (var env in environments)
            {
                if (env is IDisposable disposable)
                    disposable.Dispose();
            }
        };

        return game;
    }
}