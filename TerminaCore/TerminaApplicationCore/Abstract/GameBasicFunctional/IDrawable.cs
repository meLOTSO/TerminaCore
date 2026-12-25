namespace TerminaCore.TerminaApplicationCore.Abstract.GameBasicFunctional;

public interface IDrawable : ITerminaEnvironment
{
    public void Draw(TerminaApplicationCore.Contexts.DrawContext context);
}