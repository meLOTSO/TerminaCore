using System;
using System.Collections.Generic;
using TerminaCore.TerminaApplicationCore.Abstract;
using TerminaCore.TerminaApplicationCore.Abstract.GameBasicFunctional;
using TerminaCore.TerminaApplicationCore.Delegates;
using TerminaCore.TerminaApplicationCore.Enums;

namespace TerminaCore.TerminaApplicationCore.Builder;

public class Scene : IScene
{
    private UpdateDelegate? _update;
    private DrawDelegate? _draw;
    private OnKeyPressDelegate? _onKeyPress;
    private KeyValuePair<Type, Func<object>> _factoryItem;

    public UpdateDelegate? Update { get => _update; set => _update = value; }
    public DrawDelegate? Draw { get => _draw; set => _draw = value; }
    public OnKeyPressDelegate? OnKeyPress { get => _onKeyPress; set => _onKeyPress = value; }
    public KeyValuePair<Type, Func<object>> FactoryItem { get => _factoryItem; }

    public SceneFunctions SceneFunctions { get; set; } = SceneFunctions.All;

    public static Scene FromEnvironment<T>(SceneFunctions sceneFunctions = SceneFunctions.All) where T : class, ITerminaEnvironment, new()
    {
        var gameScene = new Scene();
        gameScene.UseEnvironment<T>(() => new T());
        gameScene.SceneFunctions = sceneFunctions;
        return gameScene;
    }

    public void UseEnvironment<T>(Func<object> factory) where T : class, ITerminaEnvironment
    {
        _factoryItem = new KeyValuePair<Type, Func<object>>(typeof(T), factory);
    }
}
