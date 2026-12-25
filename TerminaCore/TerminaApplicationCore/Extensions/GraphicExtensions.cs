using TerminaCore.Graphics;
using TerminaCore.ServiceCore.Abstract;
using TerminaCore.TerminaApplicationCore;
using TerminaCore.TerminaApplicationCore.Contexts;

namespace TerminaCore.TerminaApplicationCore.Extensions;

public static class GraphicExtensions
{
    public static IServiceCollection AddASCIIGraphic(this IServiceCollection services,
        int width, int height, char backgroundChar = ' ',
        ConsoleColor foregroundColor = default, ConsoleColor backgroundColor = default)
    {
        if (width < 0 || height < 0)
            throw new ArgumentException("Ширина и высота окна должны иметь положительные значения.");

        Console.Clear();
        services.AddSingleton<Canvas>(() => new Canvas(width, height, backgroundChar, foregroundColor, backgroundColor));
        return services;
    }

    public static TerminaApplication UseASCIIGraphic(this TerminaApplication terminaApplication)
    {
        Canvas? canvas = terminaApplication.Services.GetService<Canvas>() ?? throw new Exception("Сервис 'Canvas' не был добавлен. Воспользуйтесь AddASCIIGraphic.");

        terminaApplication.BeforeDraw += canvas.Clear;
        terminaApplication.AfterDraw += () => canvas.Render();
        terminaApplication.AfterDraw += canvas.Display;
        terminaApplication.AfterStop += () =>
        {
            Console.ResetColor();
            Console.CursorVisible = true;
        };
        return terminaApplication;
    }

    public static void Draw(this DrawContext context, Texture texture)
    {
        Canvas? canvas = context.Services.GetService<Canvas>();
        if (canvas is null) return;
        canvas.Draw(texture);
    }
    public static int GetCanvasWidth(this TerminaApplicationContext context)
    {
        Canvas? canvas = context.Services.GetService<Canvas>();
        if (canvas is null) return 0;
        return canvas.Width;
    }
    public static int GetCanvasHeight(this TerminaApplicationContext context)
    {
        Canvas? canvas = context.Services.GetService<Canvas>();
        if (canvas is null) return 0;
        return canvas.Height;
    }
    public static Canvas? GetCanvas(this TerminaApplicationContext context)
    {
        return context.Services.GetService<Canvas>();
    }
    public static Canvas GetCanvasRequired(this TerminaApplicationContext context)
    {
        return context.Services.GetServiceRequired<Canvas>();
    }
    public static int GetCanvasWidth(this DrawContext context)
    {
        Canvas? canvas = context.Services.GetService<Canvas>();
        if (canvas is null) return 0;
        return canvas.Width;
    }
    public static int GetCanvasHeight(this DrawContext context)
    {
        Canvas? canvas = context.Services.GetService<Canvas>();
        if (canvas is null) return 0;
        return canvas.Height;
    }
    public static Canvas? GetCanvas(this DrawContext context)
    {
        return context.Services.GetService<Canvas>();
    }
    public static Canvas GetCanvasRequired(this DrawContext context)
    {
        return context.Services.GetServiceRequired<Canvas>();
    }
}
