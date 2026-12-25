using System.Diagnostics;
using TerminaCore.EntityCore;
using TerminaCore.EntityCore.Abstract;
using TerminaCore.TerminaApplicationCore.Abstract.GameBasicFunctional;
using TerminaCore.TerminaApplicationCore.Contexts;
using TerminaCore.ServiceCore;

namespace TerminaCore.TerminaApplicationCore;

public class TerminaApplication : TerminaApplicationPipelineBase
{
    private bool _run = false;

    public int TargetDeltaTimeMS { get; set; } = 1000 / 60; // заданная дельта
    public float DeltaTimeSeconds { get; private set; } // фактическая дельта

    public ServiceCore.Abstract.IServiceProvider Services { get; init; } = new ServiceProvider();
    public IEntityProvider Entities { get; init; } = new EntityProvider();
    public TerminaApplicationContext TerminaApplicationContext { get; private set; }
    public UpdateContext UpdateContext { get; private set; }
    public ControlContext ControlContext { get; private set; }
    public DrawContext DrawContext { get; private set; }

    public event Action? PreFrame;
    public event Action? AfterFrame;
    public event Action? BeforeDraw;
    public event Action? AfterDraw;
    public event Action? BeforeUpdate;
    public event Action? AfterUpdate;
    public event Action? BeforeOnKeyPress;
    public event Action? AfterOnKeyPress;
    public event Action? BeforeRun;
    public event Action? AfterRun;
    public event Action? BeforeStop;
    public event Action? AfterStop;

    public TerminaApplication(TerminaApplicationPipelineBase applicationPipelineBase) : this()
    {
        UpdateCollection = new List<Delegates.UpdateDelegate>(applicationPipelineBase.UpdateCollection);
        OnKeyPressCollection = new List<Delegates.OnKeyPressDelegate>(applicationPipelineBase.OnKeyPressCollection);
        DrawCollection = new List<Delegates.DrawDelegate>(applicationPipelineBase.DrawCollection);
    }
    public TerminaApplication()
    {
        TerminaApplicationContext = new TerminaApplicationContext(this);
        UpdateContext = new UpdateContext(this);
        ControlContext = new ControlContext(this);
        DrawContext = new DrawContext(this);
    }

    private void Update()
    {
        BeforeUpdate?.Invoke();
        var updates = UpdateCollection;
        for (int i = 0; i < updates.Count; i++)
        {
            updates[i].Invoke(UpdateContext);
        }
        AfterUpdate?.Invoke();
    }

    private void Draw()
    {
        BeforeDraw?.Invoke();
        var draws = DrawCollection;
        for (int i = 0; i < draws.Count; i++)
        {
            draws[i].Invoke(DrawContext);
        }
        AfterDraw?.Invoke();
    }

    private void OnKeyPress()
    {
        int processedKeys = 0;
        while (_run && Console.KeyAvailable && processedKeys < 10)
        {
            BeforeOnKeyPress?.Invoke();
            ConsoleKeyInfo key = Console.ReadKey(intercept: true);
            ControlContext.Pressed = true;
            ControlContext.Key = key.Key;
            ControlContext.Modifiers = key.Modifiers;
            ControlContext.KeyChar = key.KeyChar;
            foreach (var c in OnKeyPressCollection)
            {
                c.Invoke(ControlContext);
                if (!_run) break;
            }
            AfterOnKeyPress?.Invoke();
            processedKeys++;
        }
        ControlContext.Pressed = false;
        ControlContext.Key = default;
        ControlContext.Modifiers = default;
    }

    public void Run()
    {
        Console.CursorVisible = false;
        Console.Clear();
        Console.TreatControlCAsInput = true;
        _run = true;

        long prevTimestamp = Stopwatch.GetTimestamp();

        BeforeRun?.Invoke();

        try
        {
            while (_run)
            {
                long frameStartTimestamp = Stopwatch.GetTimestamp();
                float rawDelta = (float)Stopwatch.GetElapsedTime(prevTimestamp).TotalSeconds;
                DeltaTimeSeconds = Math.Clamp(rawDelta, 0.0001f, 0.1f);
                prevTimestamp = frameStartTimestamp;

                PreFrame?.Invoke();
                OnKeyPress();
                if (!_run) break;

                Update();
                if (!_run) break;

                Draw();
                AfterFrame?.Invoke();

                TimeSpan elapsed = Stopwatch.GetElapsedTime(frameStartTimestamp);
                int sleepTime = TargetDeltaTimeMS - (int)elapsed.TotalMilliseconds;

                if (sleepTime > 0)
                    Thread.Sleep(sleepTime);
            }
        }
        finally
        {
            AfterStop?.Invoke();
            AfterRun?.Invoke();
            Console.CursorVisible = true;
            Console.ResetColor();
        }
    }

    public void Stop()
    {
        if (!_run) return;
        BeforeStop?.Invoke();
        _run = false;
    }
}