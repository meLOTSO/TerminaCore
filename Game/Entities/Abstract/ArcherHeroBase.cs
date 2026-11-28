using TerminaCore.Graphics;

namespace Game.Entities.Abstract;

public abstract class ArcherHeroBase : HeroBase, ICostEntity
{
    public override Texture Texture { get; } = new Texture("D");
    public abstract int Cost { get; }

    protected ArcherHeroBase()
    {
        Tag = this;
    }
}