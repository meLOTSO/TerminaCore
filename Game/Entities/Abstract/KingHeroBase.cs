using TerminaCore.Graphics;

namespace Game.Entities.Abstract;

public abstract class KingHeroBase : HeroBase, IBank
{
    public override Texture Texture { get; } = new Texture("^");

    public abstract int SummarizeValue { get; }

    protected KingHeroBase()
    {
        Tag = this;
    }
}