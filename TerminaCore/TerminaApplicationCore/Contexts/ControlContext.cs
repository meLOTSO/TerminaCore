using System;

namespace TerminaCore.TerminaApplicationCore.Contexts;

public class ControlContext : TerminaApplicationCore.Abstract.ContextBase
{
    public ConsoleKey Key { get; set; }
    public ConsoleModifiers Modifiers { get; set; }
    public char KeyChar { get; set; }
    public bool Pressed { get; set; }

    public ControlContext(TerminaApplication terminaApplication) : base(terminaApplication)
    {
    }
}