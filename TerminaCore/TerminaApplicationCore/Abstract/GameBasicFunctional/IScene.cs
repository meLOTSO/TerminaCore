using System;
using System.Collections.Generic;
using TerminaCore.TerminaApplicationCore.Contexts;
using TerminaCore.TerminaApplicationCore.Delegates;
using TerminaCore.TerminaApplicationCore.Enums;

namespace TerminaCore.TerminaApplicationCore.Abstract.GameBasicFunctional;

public interface IScene
{
    public OnKeyPressDelegate? OnKeyPress { get; set; }
    public UpdateDelegate? Update { get; set; }
    public DrawDelegate? Draw { get; set; }
    public KeyValuePair<Type, Func<object>> FactoryItem { get; }
    public SceneFunctions SceneFunctions { get; set; }
}
