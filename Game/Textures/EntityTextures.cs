using Game.Entities.Civilizations.Enums;
using TerminaCore.Graphics;

namespace Game.Textures;

public static class EntityTextures
{
    // ===================== HUMAN =====================

    public static readonly Texture HumanKingTexture = new Texture(new List<string>()
    {
        "      .  +  .       ",
        "     /|\\ | /|\\      ",
        "    /_|__O__|_\\     ",
        "     (  o_o  )      ",
        "    .-| === |-.     ",
        "   /  |=====|  \\    ",
        "  | | |  |  | | |   ",
        "  |_| |  |  | |_|   ",
        "     /   |   \\      ",
        "    /____|____\\     "
    });

    public static readonly Texture HumanWarriorTexture = new Texture(new List<string>()
    {
        "        .-.         ",
        "       (o_o)      /|",
        "     .-[===]-.   // ",
        "    /  | + |  \\ //  ",
        "   | [=|===|=] ||   ",
        "   |   | + |   ||   ",
        "    \\  |___|  //    ",
        "     '-|   |-'      ",
        "      /     \\       ",
        "     d       b      "
    });

    public static readonly Texture HumanArcherTexture = new Texture(new List<string>()
    {
        "       _.-._        ",
        "      / o_o \\    \\  ",
        "     |  ===  |   |\\ ",
        "    .-\\     /-.  | \\",
        "   /   |===|   \\ | |",
        "  |    |   |====>| |",
        "   \\   |___|   / | /",
        "    '-./   \\.-'  |/ ",
        "      /     \\    /  ",
        "     d       b      "
    });

    public static readonly Texture HumanBankTexture = new Texture(new List<string>()
    {
        "      _.-^-._       ",
        "    .'  [$]  '.     ",
        "   /___________\\    ",
        "   |  _  _  _  |    ",
        "   | | || || | |    ",
        "   | |_||_||_| |    ",
        "   |   .---.   |    ",
        "  _|___|$$$|___|_   ",
        " /     |   |     \\  ",
        "/______|___|______\\ "
    });

    // ===================== ELF =====================

    public static readonly Texture ElfKingTexture = new Texture(new List<string>()
    {
        "       /\\|/\\        ",
        "      <  *  >    *  ",
        "     /( o_o )\\   |  ",
        "    /  \\===/  \\  |  ",
        "   /  .-| |-.  \\ |  ",
        "  /  /  | |  \\  \\|  ",
        " /__/   | |   \\__|  ",
        "   |    | |    | |  ",
        "   |   /   \\   | |  ",
        "   '  /     \\  ' |  "
    });

    public static readonly Texture ElfWarriorTexture = new Texture(new List<string>()
    {
        "       _/^\\_     )  ",
        "      < o_o >   /   ",
        "     .-\\===/   /    ",
        "    /  /| |\\  /     ",
        "   /  / | | \\/      ",
        "  '  |  | |  |      ",
        "     |  |_|  |      ",
        "      \\/   \\/       ",
        "      /     \\       ",
        "     /       \\      "
    });

    public static readonly Texture ElfArcherTexture = new Texture(new List<string>()
    {
        "       _/^\\_     _  ",
        "      / o_o \\   / \\ ",
        "     /  \\=/  \\ |   |",
        "    / .-|-|-. \\|   |",
        "   / /  | |  \\-|-- >",
        "  /_/   | |  / |   |",
        "   |    |_| /  |   |",
        "   |    / \\    \\_ / ",
        "   '   /   \\        ",
        "      /     \\       "
    });

    public static readonly Texture ElfBankTexture = new Texture(new List<string>()
    {
        "         ^          ",
        "        / \\         ",
        "       / * \\        ",
        "      /.'$'.\\       ",
        "     //_____\\\\      ",
        "    || / | \\ ||     ",
        "    || | $ | ||     ",
        "   _||_|___|_||_    ",
        "  /  /       \\  \\   ",
        " /__/_________\\__\\  "
    });

    // ===================== ORK =====================

    public static readonly Texture OrkKingTexture = new Texture(new List<string>()
    {
        "   \\           /    ",
        "    \\\\ .-.-. //  __ ",
        "     \\( >_< )/  /  |",
        "    .-=[###]=-./   |",
        "   /  /|XXX|\\  \\___|",
        "  |  / |XXX| \\  |  |",
        "  |_|  |___|  |_|  |",
        "      /     \\      |",
        "     /       \\     |",
        "    [__]   [__]     "
    });

    public static readonly Texture OrkWarriorTexture = new Texture(new List<string>()
    {
        "      \\     /    __ ",
        "       (>_<)    /  |",
        "     /-[###]-\\ /   |",
        "    /  |XXX|  X____|",
        "   |   |XXX|   |   |",
        "   |   |___|   |   |",
        "    \\ /     \\ /     ",
        "     /       \\      ",
        "    /         \\     ",
        "   [__]     [__]    "
    });

    public static readonly Texture OrkArcherTexture = new Texture(new List<string>()
    {
        "        |||         ",
        "       (>_<)    \\   ",
        "     .-=[#]=-.   \\  ",
        "    /  |XXX|  \\   | ",
        "   |   |XXX|===|==> ",
        "    \\  |___|  /   | ",
        "     '-/   \\-'   /  ",
        "      /     \\   /   ",
        "     /       \\      ",
        "    [__]   [__]     "
    });

    public static readonly Texture OrkBankTexture = new Texture(new List<string>()
    {
        "  ^    _.-._    ^   ",
        " /|\\ .' [$) '. /|\\  ",
        " |||/_________\\|||  ",
        " ||||  _   _  ||||  ",
        " |||| |$| |$| ||||  ",
        " |||| |_| |_| ||||  ",
        " ||||  .---.  ||||  ",
        "_||||__|$$$|__||||_ ",
        "|  /   |   |   \\  | ",
        "|_/____|___|____\\_| "
    });

    // ===================== VAMPIRE =====================

    public static readonly Texture VampireKingTexture = new Texture(new List<string>()
    {
        "     |\\  /\\  /|     ",
        "     | \\(o_o)/ |    ",
        "    /|  \\^v^/  |\\   ",
        "   / | .-=== -.| \\  ",
        "  /  |/  |+|  \\|  \\ ",
        " |   |   |+|   |   |",
        " |  /    |_|    \\  |",
        " | /    /   \\    \\ |",
        " |/    /     \\    \\|",
        "      d       b     "
    });

    public static readonly Texture VampireWarriorTexture = new Texture(new List<string>()
    {
        "      |\\ .-._ /|    ",
        "      | (o_o)  |  / ",
        "       \\ \\^/  /  /  ",
        "     .-[=====]-./   ",
        "    /  | \\+/ | X    ",
        "   |  [|  +  |]     ",
        "   |   |_____|      ",
        "    \\  /     \\      ",
        "     '/       \\     ",
        "     d         b    "
    });

    public static readonly Texture VampireArcherTexture = new Texture(new List<string>()
    {
        "       _.-^-._      ",
        "      / (o_o) \\   | ",
        "     /|  \\^/  |\\__| ",
        "    / | .-=-. |===+>",
        "   /  |/ |+| \\|   | ",
        "  |   |  |+|  |   | ",
        "  |   \\  |_|  /     ",
        "   \\   '/   \\'      ",
        "    '  /     \\      ",
        "      d       b     "
    });

    public static readonly Texture VampireBankTexture = new Texture(new List<string>()
    {
        "         /|\\        ",
        "    ^v^ / + \\ ^v^   ",
        "       /_____\\      ",
        "      /| [$] |\\     ",
        "     / |_____| \\    ",
        "    |  _  _  _  |   ",
        "    | | || || | |   ",
        "   _|_|_||_||_|_|_  ",
        "  /    /  |  \\    \\ ",
        " /____/___|___\\____\\"
    });

    public static readonly Dictionary<CivilizationType, Dictionary<HeroType, Texture>> CivilizationHeroTextures = new()
    {
        [CivilizationType.Human] = new()
        {
            [HeroType.King] = HumanKingTexture,
            [HeroType.Warrior] = HumanWarriorTexture,
            [HeroType.Archer] = HumanArcherTexture
        },
        [CivilizationType.Elf] = new()
        {
            [HeroType.King] = ElfKingTexture,
            [HeroType.Warrior] = ElfWarriorTexture,
            [HeroType.Archer] = ElfArcherTexture
        },
        [CivilizationType.Ork] = new()
        {
            [HeroType.King] = OrkKingTexture,
            [HeroType.Warrior] = OrkWarriorTexture,
            [HeroType.Archer] = OrkArcherTexture
        },
        [CivilizationType.Vampyr] = new()
        {
            [HeroType.King] = VampireKingTexture,
            [HeroType.Warrior] = VampireWarriorTexture,
            [HeroType.Archer] = VampireArcherTexture
        }
    };

    public static readonly Dictionary<CivilizationType, Dictionary<TowerType, Texture>> CivilizationTowerTextures = new()
    {
        [CivilizationType.Human] = new() { [TowerType.Bank] = HumanBankTexture },
        [CivilizationType.Elf] = new() { [TowerType.Bank] = ElfBankTexture },
        [CivilizationType.Ork] = new() { [TowerType.Bank] = OrkBankTexture },
        [CivilizationType.Vampyr] = new() { [TowerType.Bank] = VampireBankTexture }
    };
}