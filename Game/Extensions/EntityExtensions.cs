using Game.Entities.Abstract;
using Game.Entities.Civilizations.Enums;
using TerminaCore.Graphics;

public class EntityInfoTextures
{
    public EntityType EntityType { get; private set; } = EntityType.Base;

    public Texture Name { get; private set; }
    public Texture Health { get; private set; }
    public Texture Armor { get; private set; }
    public Texture Damage { get; private set; }
    public Texture AttackPlus { get; private set; }
    public Texture Cost { get; private set; }
    public Texture Summarize { get; private set; }

    public EntityInfoTextures(int nameLength, int healthLength, int armorLength, int damageLenght, int attackPlusLength, int costLength, int summarizeLength, char ignoreSymbol = ' ')
    {
        Name = new Texture(nameLength, 1) { IgnoreSet = [ignoreSymbol] };
        Health = new Texture(healthLength, 1) { IgnoreSet = [ignoreSymbol] };
        Armor = new Texture(armorLength, 1) { IgnoreSet = [ignoreSymbol] };
        Damage = new Texture(damageLenght, 1) { IgnoreSet = [ignoreSymbol] };
        AttackPlus = new Texture(attackPlusLength, 1) { IgnoreSet = [ignoreSymbol] };
        Cost = new Texture(costLength, 1) { IgnoreSet = [ignoreSymbol] };
        Summarize = new Texture(summarizeLength, 1) { IgnoreSet = [ignoreSymbol] };
    }

    public void SetInfo(EntityBase entity)
    {
        Name.WriteToBuffer(entity.Name);
        Health.WriteToBuffer(entity.Health.ToString());
        Armor.WriteToBuffer(entity.Armor.ToString());
        if (entity.Tag is HeroBase hero)
        {
            Damage.WriteToBuffer(hero.Damage.ToString());

        }
    }
}

// public static class EntityExtensions
// {
//     public static
// }