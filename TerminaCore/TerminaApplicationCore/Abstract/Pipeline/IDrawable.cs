namespace TerminaCore.TerminaApplicationCore.Abstract.Pipeline;

public interface IDrawable : ITerminaEnvironment
{
    public void Draw(TerminaApplicationCore.Contexts.DrawContext context);
}