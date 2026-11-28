using TerminaCore.Graphics;

namespace Game.Entities.Abstract;

public abstract class WarriorHeroBase : HeroBase, ICostEntity
{
    public override Texture Texture { get; } = new Texture("/");
    public abstract int Cost { get; }

    protected WarriorHeroBase()
    {
        Tag = this;
    }
}