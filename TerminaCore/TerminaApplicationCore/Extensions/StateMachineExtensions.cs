using TerminaCore.TerminaApplicationCore.Abstract.GameBasicFunctional;
using TerminaCore.TerminaApplicationCore.Delegates;
using TerminaCore.TerminaApplicationCore.Contexts;
using TerminaCore.ServiceCore.Abstract;
using TerminaCore.StateCore;
using TerminaCore.StateCore.Builder;
using TerminaCore.Debug;
using TerminaCore.TerminaApplicationCore.Abstract;
using TerminaCore.TerminaApplicationCore.Enums;
using TerminaCore.StateCore.Delegates;

namespace TerminaCore.TerminaApplicationCore.Extensions;

public static class StateMachineExtensions
{
    public static void AddStateMachine<TKey>(
        this IServiceCollection services,
        Action<StateMachineBuilder<TKey, IScene>> configure) where TKey : notnull
    {
        var builder = new StateMachineBuilder<TKey, IScene>();
        configure(builder);
        services.AddSingleton<StateMachine<TKey, IScene>>(() => builder.Build());
    }

    public static void UseStateMachine<TKey>(this TerminaApplication terminaApplication) where TKey : notnull
    {
        var stateMachine = terminaApplication.Services.GetService<StateMachine<TKey, IScene>>();
        if (stateMachine is null) return;

        terminaApplication.PreFrame += stateMachine.ApplyPendingState;

        Dictionary<Type, object> environments = new();
        foreach (var stateValuePair in stateMachine.StateValueData)
        {
            foreach (IScene gameScene in stateValuePair.Value)
            {
                Type type = gameScene.FactoryItem.Key;

                if (gameScene.FactoryItem.Value is null)
                    throw new InvalidOperationException($"В сцене не зарегистрирована фабрика окружения (FactoryItem пуст).");

                if (!environments.TryGetValue(type, out object? environment))
                {
                    environment = gameScene.FactoryItem.Value.Invoke();
                    environments.Add(type, environment);

                    FileDebug.WriteLine($"UseStateMachine: TryReleaseEntity({type.Name}, {environment})");
                    terminaApplication.Entities.TryReleaseEntity(type, environment);
                }

                if (gameScene.SceneFunctions.HasFlag(SceneFunctions.Update) && environment is IUpdateable u) gameScene.Update = u.Update;
                if (gameScene.SceneFunctions.HasFlag(SceneFunctions.OnKeyPress) && environment is IControl c) gameScene.OnKeyPress = c.OnKeyPress;
                if (gameScene.SceneFunctions.HasFlag(SceneFunctions.Draw) && environment is IDrawable d) gameScene.Draw = d.Draw;
            }
        }
        foreach (var environment in environments.Values)
        {
            if (environment is IInitializableEnvironment initializableEnvironment)
                initializableEnvironment.Initialize(terminaApplication.TerminaApplicationContext);
        }

        stateMachine.AddOnStateChangedHandler(stateContext =>
        {
            // освобождение ресурсов при смене состояния в окружениях, реализующих IExitEnvironment 
            if (stateContext.HasPreviousState
                && stateContext.PreviousState is not null
                && stateMachine.StateValueData.TryGetValue(stateContext.PreviousState, out var previousScenes))
            {
                foreach (var scene in previousScenes)
                {
                    Type type = scene.FactoryItem.Key;
                    if (environments.TryGetValue(type, out var env))
                    {
                        if (env is IExitEnvironment exitEnvironment)
                            exitEnvironment.OnExit();
                    }
                }
            }

            if (stateContext.CurrentState is not null)
            {
                foreach (var scene in stateContext.CurrentValues)
                {
                    Type type = scene.FactoryItem.Key;
                    if (environments.TryGetValue(type, out var env))
                    {
                        if (env is IOpenEnvironment openEnvironment)
                            openEnvironment.OnOpen();
                    }
                }
            }

            terminaApplication.UpdateCollection.Clear();
            terminaApplication.OnKeyPressCollection.Clear();
            terminaApplication.DrawCollection.Clear();

            foreach (var scene in stateContext.CurrentValues)
            {
                if (scene.Update is UpdateDelegate u) terminaApplication.UpdateCollection.Add(u);
                if (scene.OnKeyPress is OnKeyPressDelegate o) terminaApplication.OnKeyPressCollection.Add(o);
                if (scene.Draw is DrawDelegate d) terminaApplication.DrawCollection.Add(d);
            }
        });

        terminaApplication.AfterStop += () =>
        {
            foreach (var env in environments.Values)
            {
                if (env is IDisposable disposable)
                    disposable.Dispose();
            }
            environments.Clear();
        };
    }

    public static StateContext<TKey, IScene>? GetStateContext<TKey>(
        this TerminaCore.ServiceCore.Abstract.IServiceProvider serviceProvider) where TKey : notnull
    {
        var service = serviceProvider.GetService<StateMachine<TKey, IScene>>();
        if (service is null) return null;
        return service.StateContext;
    }

    public static void SetState<TKey>(
        this TerminaApplicationContext terminaApplicationContext,
        TKey state) where TKey : notnull
    {
        var stateContext = terminaApplicationContext.Services.GetStateContext<TKey>();
        stateContext?.SetState(state, true);
    }
    public static void SetState<TKey>(
        this TerminaApplication terminaApplication,
        TKey state) where TKey : notnull
    {
        var stateContext = terminaApplication.Services.GetStateContext<TKey>();
        stateContext?.SetState(state, true);
    }

    public static void AddOnStateChangedHandler<TKey>(this TerminaApplicationContext context, StateChangedDelegate<TKey, IScene> handler) where TKey : notnull
    {
        var sm = context.Services.GetService<StateMachine<TKey, IScene>>();
        if (sm is null) return;
        sm.AddOnStateChangedHandler(handler);
    }
}