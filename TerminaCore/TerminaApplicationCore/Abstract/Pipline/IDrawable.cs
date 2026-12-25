namespace TerminaCore.TerminaApplicationCore.Abstract.Pipline;

public interface IDrawable : ITerminaEnvironment
{
    public void Draw(TerminaApplicationCore.Contexts.DrawContext context);
}