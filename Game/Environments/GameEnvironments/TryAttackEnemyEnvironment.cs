using System.Diagnostics.SymbolStore;
using Game.Entities.Abstract;
using Game.Entities.Civilizations;
using Game.Entities.Civilizations.Enums;
using Game.Textures;
using TerminaCore.DOMCore;
using TerminaCore.DOMCore.Enums;
using TerminaCore.EntityCore;
using TerminaCore.TerminaApplicationCore.Abstract;
using TerminaCore.TerminaApplicationCore.Abstract.GameBasicFunctional;
using TerminaCore.TerminaApplicationCore.Contexts;
using TerminaCore.TerminaApplicationCore.Extensions;
using TerminaCore.Graphics;
using TerminaCore.Graphics.Style;

public class TryAttackEnemyEnvironment : TerminaEnvironmentBase, IControl, IDrawable, IUpdateable, IOpenEnvironment, IExitEnvironment
{
    private const int GAP = 4;
    private const ConsoleColor LABEL_FG_COLOR = ConsoleColor.Gray;
    private const ConsoleColor LABEL_BG_COLOR = ConsoleColor.Black;
    private const int TIMEOUT_COUNT = 20;
    private const int DAMAGE_TIMEOUT_COUNT = 4;
    private const char HEALTH_CHANGER_SYMBOL = '_';
    private readonly Nums _numsTextures = new Nums();
    private readonly Game.Tools.Timer _timer = new Game.Tools.Timer(0.2f);
    private readonly Game.Tools.Timer _damageTimer = new Game.Tools.Timer(0.4f);

    private int _damageTimeoutCount = 0;
    private int _timoutCount = TIMEOUT_COUNT;
    private int _attackResult = 0;
    private Entity<CivilizationsInterface> _civilizationInterfaceEntity = null!;
    private Entity<ActiveHero> _activeHeroEntity = null!;
    private Entity<AviableHeroes> _heroesEntity = null!;

    private ModelNode _btnLabelsNode = null!;

    private ModelNode _header = null!;
    private Texture _heroCivTypeTexture = new Texture(20, 1);
    private Texture _enemyCivTypeTexture = new Texture(20, 1);
    private Texture _heroCivNameTexture = new Texture(20, 1);
    private Texture _enemyCivNameTexture = new Texture(20, 1);

    private ModelNode _windowNode = null!;
    private Texture _heroNameTexture = new Texture(40, 1);
    private Texture _enemyNameTexture = new Texture(40, 1);
    private Texture _heroDamageTexture = new Texture(2, 1);
    private Texture _heroStrongTexture = new Texture(2, 1);
    private Texture _heroStrongWindowTexture = new Texture(2, 1);
    private Texture _enemyArmorTexture = new Texture(2, 1);
    private Texture _enemyHealthTexture = new Texture(2, 1);

    private Texture _heroTexture = new Texture(20, 10) { IgnoreSet = [] };
    private Texture _enemyTexture = new Texture(20, 10) { IgnoreSet = [] };

    private Texture _randomValueTexture = new Texture(2, 1);
    private Texture _firstNumTexture = new Texture(4, 4) { IgnoreSet = [] };
    private Texture _secondNumTexture = new Texture(4, 4) { IgnoreSet = [] };
    private Texture _backgroundTexture = null!;
    string _resultEnemyHealth => Math.Clamp(_activeHeroEntity.Value!.Enemy!.Health - _activeHeroEntity.Value!.Hero!.Damage, 0, 99).ToString().PadLeft(2);
    private bool _showBtnLabels = false;

    public TryAttackEnemyEnvironment()
    {
        _timer.OnTimeout += OnTimeOutHanler;
    }

    private void OnDamageTimerTimeout(Game.Tools.Timer timer)
    {
        if (_damageTimeoutCount == DAMAGE_TIMEOUT_COUNT)
        {
            timer.Stop();
            _showBtnLabels = true;
            _activeHeroEntity.Value!.Enemy!.GetDamage(_activeHeroEntity.Value!.Hero!.Damage);
            return;
        }
        int index = _damageTimeoutCount % _enemyHealthTexture.Width;
        if (_enemyHealthTexture.Buffer[index] == HEALTH_CHANGER_SYMBOL)
        {
            _enemyHealthTexture.ForegroundColor = ConsoleColor.Red;
            _enemyHealthTexture.Buffer[index] = _resultEnemyHealth[index];
        }
        else
        {
            _enemyHealthTexture.Buffer[index] = HEALTH_CHANGER_SYMBOL;
        }
        _damageTimeoutCount++;
    }

    private void OnTimeOutHanler(Game.Tools.Timer timer)
    {
        _timoutCount -= 1;
        UpdateAttackResult();
        if (_timoutCount <= 0)
        {
            timer.Stop();
            TimeoutCountAppliedHandler();
        }
    }

    private void TimeoutCountAppliedHandler()
    {
        var enemy = _activeHeroEntity.Value!.Enemy!;
        if (_attackResult >= enemy.Armor)
        {
            _damageTimer.Start();
        }
        else _showBtnLabels = true;
    }

    private void UpdateAttackResult()
    {
        int attack = Random.Shared.Next(21);
        _randomValueTexture.WriteToBuffer(attack.ToString().PadLeft(2));

        _attackResult = Math.Clamp(attack + _activeHeroEntity.Value!.Hero!.AttackPlus, 0, 99);
        int first = _attackResult / 10;
        int second = _attackResult % 10;

        _numsTextures.NumberTextures[first].Buffer.AsSpan().CopyTo(_firstNumTexture.Buffer);
        _numsTextures.NumberTextures[second].Buffer.AsSpan().CopyTo(_secondNumTexture.Buffer);

        ConsoleColor color = _attackResult >= _activeHeroEntity.Value!.Enemy!.Armor ? ConsoleColor.Green : ConsoleColor.Red;
        _firstNumTexture.ForegroundColor = color;
        _secondNumTexture.ForegroundColor = color;
    }

    public void Draw(DrawContext context)
    {
        context.Draw(_backgroundTexture);
        _windowNode.ForEachBFS(node => context.Draw(node.Texture));
        _header.ForEachBFS(node => context.Draw(node.Texture));

        if (_showBtnLabels)
            _btnLabelsNode.ForEachBFS(node => context.Draw(node.Texture));
    }

    public void OnKeyPress(ControlContext controlContext)
    {
        if (controlContext.Key == ConsoleKey.Enter && _showBtnLabels)
        {
            if (_heroesEntity.Value!.Heroes.Count == 0)
                TerminaApplicationContext.SetState(GameState.CivilizationMenu);
            else
                TerminaApplicationContext.SetState(GameState.CivilizationAttack);
        }
    }

    public void Update(UpdateContext updateContext)
    {
        _timer.Update(updateContext);
        _damageTimer.Update(updateContext);
    }

    public void OnOpen()
    {
        _timoutCount = TIMEOUT_COUNT;
        _damageTimeoutCount = 0;
        _damageTimer.Stop();
        _damageTimer.Reset();

        UpdateAttackResult();
        var heroTexture = GetEntityTexture(_activeHeroEntity.Value!.Hero!, _activeHeroEntity.Value!.HeroCivilizationBag.CivilizationModel.CivilizationType);
        var enemyTexture = GetEntityTexture(_activeHeroEntity.Value!.Enemy!, _activeHeroEntity.Value!.EnemyCivilizationBag.CivilizationModel.CivilizationType);

        _heroCivTypeTexture.WriteToBuffer(_activeHeroEntity.Value!.HeroCivilizationBag.CivilizationModel.CivilizationType.ToString());
        _enemyCivTypeTexture.WriteToBufferEnd(_activeHeroEntity.Value!.EnemyCivilizationBag.CivilizationModel.CivilizationType.ToString());

        _heroCivNameTexture.WriteToBuffer(_activeHeroEntity.Value!.HeroCivilizationBag.CivilizationName);
        _enemyCivNameTexture.WriteToBufferEnd(_activeHeroEntity.Value!.EnemyCivilizationBag.CivilizationName);

        _heroNameTexture.WriteToBuffer(_activeHeroEntity.Value!.Hero!.Name);
        _enemyNameTexture.WriteToBufferEnd(_activeHeroEntity.Value!.Enemy!.Name);

        string attackPlus = _activeHeroEntity.Value!.Hero.AttackPlus >= 0 ? $"+{_activeHeroEntity.Value!.Hero.AttackPlus}" : _activeHeroEntity.Value!.Hero.AttackPlus.ToString();
        _heroStrongWindowTexture.WriteToBuffer(attackPlus);

        _heroDamageTexture.WriteToBuffer(_activeHeroEntity.Value!.Hero!.Damage.ToString());
        _heroStrongTexture.WriteToBuffer(attackPlus);

        _enemyArmorTexture.WriteToBuffer(_activeHeroEntity.Value!.Enemy!.Armor.ToString());
        _enemyHealthTexture.WriteToBuffer(_activeHeroEntity.Value!.Enemy!.Health.ToString());

        int strideHero = heroTexture.Width + 1;
        int strideEnemy = enemyTexture.Width + 1;
        int stride = _heroTexture.Width + 1;
        for (int i = 0; i < _heroTexture.Height; i++)
        {
            heroTexture.Buffer.AsSpan(strideHero * i, _heroTexture.Width)
                .CopyTo(_heroTexture.Buffer.AsSpan(stride * i, _heroTexture.Width));
            enemyTexture.Buffer.AsSpan(strideEnemy * i, _enemyTexture.Width)
                .CopyTo(_enemyTexture.Buffer.AsSpan(stride * i, _enemyTexture.Width));
        }

        UpdateColors();

        _timer.Start();
    }

    private Texture GetEntityTexture(EntityBase entity, CivilizationType civilizationType)
    {
        if (entity.Tag is KingHeroBase)
            return EntityTextures.CivilizationHeroTextures[civilizationType][HeroType.King];

        if (entity.Tag is WarriorHeroBase)
            return EntityTextures.CivilizationHeroTextures[civilizationType][HeroType.Warrior];

        if (entity.Tag is ArcherHeroBase)
            return EntityTextures.CivilizationHeroTextures[civilizationType][HeroType.Archer];

        if (entity.Tag is BankTowerBase)
            return EntityTextures.CivilizationTowerTextures[civilizationType][TowerType.Bank];

        throw new InvalidOperationException("Не удалось получить текстуру героя.");
    }

    public void OnExit()
    {
        _timer.Reset();
        _damageTimer.Reset();
        _showBtnLabels = false;
        _enemyHealthTexture.ForegroundColor = LABEL_FG_COLOR;
    }

    public override void Initialize(TerminaApplicationContext context)
    {
        base.Initialize(context);
        var canvas = context.GetCanvasRequired();

        _civilizationInterfaceEntity = context.Entities.GetEntity<CivilizationsInterface>();
        _activeHeroEntity = context.Entities.GetEntity<ActiveHero>();
        _heroesEntity = context.Entities.GetEntity<AviableHeroes>();
        _backgroundTexture = new Texture(canvas.Width, canvas.Height, backgroundColor: ConsoleColor.DarkYellow) { IgnoreSet = [] };

        InitializeBtnLabels(canvas);
        InitializeHeader(canvas);
        InitializeWindow(canvas);

        _damageTimer.OnTimeout += OnDamageTimerTimeout;
    }

    private void InitializeBtnLabels(Canvas canvas)
    {
        _btnLabelsNode = new ModelNode(new Texture(canvas.Width - GAP * 2, 1));

        var enterBtnLabelNode = new ModelNode(new Texture("[Enter]", LABEL_FG_COLOR, LABEL_BG_COLOR));

        _btnLabelsNode.AddChild(enterBtnLabelNode);
        _btnLabelsNode.ApplyStyle(style =>
        {
            style.Display = Display.Flex;
            style.FlexPath = FlexPath.FlexRow;
            style.JustifyContent = FlexPosition.End;
            style.X = GAP;
            style.Y = canvas.Height - 1;
        });

        enterBtnLabelNode.Texture.ZIndex = 20;

        _btnLabelsNode.UpdateStyleBFS();
    }

    private void InitializeHeader(Canvas canvas)
    {
        _header = new ModelNode(new Texture(canvas.Width - GAP * 2, 2));

        var heroCivTypeNode = new ModelNode(_heroCivTypeTexture);
        var heroCivNameNode = new ModelNode(_heroCivNameTexture);
        var enemyCivTypeNode = new ModelNode(_enemyCivTypeTexture);
        var enemyCivNameNode = new ModelNode(_enemyCivNameTexture);

        var civTypeNode = new ModelNode(new Texture(_header.Texture.Width, 1));
        var civNameNode = new ModelNode(new Texture(_header.Texture.Width, 1));

        civTypeNode.AddChild(heroCivTypeNode);
        civTypeNode.AddChild(enemyCivTypeNode);
        civTypeNode.ApplyStyle(ModelNodeStyles.ButtonLabelsStyling);

        civNameNode.AddChild(heroCivNameNode);
        civNameNode.AddChild(enemyCivNameNode);
        civNameNode.ApplyStyle(ModelNodeStyles.ButtonLabelsStyling);

        _header.AddChild(civTypeNode);
        _header.AddChild(civNameNode);

        _header.ApplyStyle(style =>
        {
            style.Display = Display.Flex;
            style.FlexPath = FlexPath.FlexColumn;
            style.Y = 2;
            style.X = GAP;
        });

        _header.UpdateStyleBFS();
    }

    private void InitializeWindow(Canvas canvas)
    {
        _windowNode = new ModelNode(new Texture(canvas.Width - GAP * 2, 20) { IgnoreSet = [] });

        var body = new ModelNode(new Texture(canvas.Width, canvas.Height));

        // HEADER

        var heroNameNode = new ModelNode(_heroNameTexture);
        var enemyNameNode = new ModelNode(_enemyNameTexture);
        heroNameNode.Texture.ZIndex = 10;
        enemyNameNode.Texture.ZIndex = 10;

        var namesNode = new ModelNode(new Texture(_windowNode.Texture.Width - GAP, 1));
        namesNode.AddChild(heroNameNode);
        namesNode.AddChild(enemyNameNode);
        namesNode.ApplyStyle(ModelNodeStyles.ButtonLabelsStyling);

        var heroDamageTitleNode = new ModelNode(new Texture("Damage: "));
        var heroDamageNode = new ModelNode(_heroDamageTexture);
        var heroStrongTitleNode = new ModelNode(new Texture(", Strong: "));
        var heroStrongNode = new ModelNode(_heroStrongTexture);
        heroDamageTitleNode.Style.Color = ConsoleColor.Gray;
        heroDamageNode.Style.Color = ConsoleColor.Gray;
        heroStrongTitleNode.Style.Color = ConsoleColor.Gray;
        heroStrongNode.Style.Color = ConsoleColor.Gray;
        heroDamageTitleNode.Texture.ZIndex = 10;
        heroDamageNode.Texture.ZIndex = 10;
        heroStrongTitleNode.Texture.ZIndex = 10;
        heroStrongNode.Texture.ZIndex = 10;

        var heroInfoNode = new ModelNode(new Texture(heroDamageTitleNode.Texture.Width + heroDamageNode.Texture.Width + heroStrongTitleNode.Texture.Width + heroStrongNode.Texture.Width, 1));
        heroInfoNode.AddChild(heroDamageTitleNode);
        heroInfoNode.AddChild(heroDamageNode);
        heroInfoNode.AddChild(heroStrongTitleNode);
        heroInfoNode.AddChild(heroStrongNode);
        heroInfoNode.ApplyStyle(ModelNodeStyles.ButtonLabelsStyling);

        var enemyArmorTitleNode = new ModelNode(new Texture("Armor: "));
        var enemyArmorNode = new ModelNode(_enemyArmorTexture);
        var enemyHealthTitleNode = new ModelNode(new Texture(", Health: "));
        var enemyHealthNode = new ModelNode(_enemyHealthTexture);
        enemyArmorTitleNode.Style.Color = ConsoleColor.Gray;
        enemyArmorNode.Style.Color = ConsoleColor.Gray;
        enemyHealthTitleNode.Style.Color = ConsoleColor.Gray;
        enemyHealthNode.Style.Color = ConsoleColor.Gray;
        enemyArmorTitleNode.Texture.ZIndex = 10;
        enemyArmorNode.Texture.ZIndex = 10;
        enemyHealthTitleNode.Texture.ZIndex = 10;
        enemyHealthNode.Texture.ZIndex = 10;

        var enemyInfoNode = new ModelNode(new Texture(enemyArmorTitleNode.Texture.Width + enemyArmorNode.Texture.Width + enemyHealthTitleNode.Texture.Width + enemyHealthNode.Texture.Width, 1));
        enemyInfoNode.AddChild(enemyArmorTitleNode);
        enemyInfoNode.AddChild(enemyArmorNode);
        enemyInfoNode.AddChild(enemyHealthTitleNode);
        enemyInfoNode.AddChild(enemyHealthNode);
        enemyInfoNode.ApplyStyle(ModelNodeStyles.ButtonLabelsStyling);

        var entityParamsInfoNode = new ModelNode(new Texture(_windowNode.Texture.Width - GAP, 1));
        entityParamsInfoNode.AddChild(heroInfoNode);
        entityParamsInfoNode.AddChild(enemyInfoNode);
        entityParamsInfoNode.ApplyStyle(ModelNodeStyles.ButtonLabelsStyling);

        var windowHeader = new ModelNode(new Texture(_windowNode.Texture.Width, 2));
        windowHeader.AddChild(namesNode);
        windowHeader.AddChild(entityParamsInfoNode);
        windowHeader.ApplyStyle(style =>
        {
            style.Display = Display.Flex;
            style.FlexPath = FlexPath.FlexColumn;
            style.FlexPosition = FlexPosition.Center;
            style.Y = 1;
        });

        // ENTITIES

        var heroTextureOuterNode = new ModelNode(new Texture(40, 10));
        var heroTextureNode = new ModelNode(_heroTexture);
        heroTextureOuterNode.AddChild(heroTextureNode);
        heroTextureOuterNode.ApplyStyle(style =>
        {
            style.Display = Display.Flex;
            style.JustifyContent = FlexPosition.Center;
        });
        heroTextureNode.Texture.ZIndex = 10;

        var enemyTextureOuterNode = new ModelNode(new Texture(40, 10));
        var enemyTextureNode = new ModelNode(_enemyTexture);
        enemyTextureOuterNode.AddChild(enemyTextureNode);
        enemyTextureOuterNode.ApplyStyle(style =>
        {
            style.Display = Display.Flex;
            style.JustifyContent = FlexPosition.Center;
        });
        enemyTextureNode.Texture.ZIndex = 10;

        var entityTextures = new ModelNode(new Texture(_windowNode.Texture.Width, 10));
        entityTextures.AddChild(heroTextureOuterNode);
        entityTextures.AddChild(enemyTextureOuterNode);
        entityTextures.ApplyStyle(style =>
        {
            style.Display = Display.Flex;
            style.FlexPath = FlexPath.FlexRow;
            style.JustifyContent = FlexPosition.SpaceAround;
            style.Y = -4;
        });

        // ATTACK

        var attackOuterNode = new ModelNode(new Texture(canvas.Width, 6));

        var randomValue = new ModelNode(_randomValueTexture);
        var heroStrongWindowNode = new ModelNode(_heroStrongWindowTexture);
        var rNode = new ModelNode(new Texture("="));
        randomValue.Style.Color = ConsoleColor.White;
        heroStrongWindowNode.Style.Color = ConsoleColor.DarkYellow;
        rNode.Style.Color = ConsoleColor.Gray;
        randomValue.Texture.ZIndex = 10;
        heroStrongWindowNode.Texture.ZIndex = 10;
        rNode.Texture.ZIndex = 10;

        var attackInfoNode = new ModelNode(new Texture(randomValue.Texture.Width + heroStrongWindowNode.Texture.Width + rNode.Texture.Width + 2, 1));
        attackInfoNode.AddChild(randomValue);
        attackInfoNode.AddChild(heroStrongWindowNode);
        attackInfoNode.AddChild(rNode);
        attackInfoNode.ApplyStyle(ModelNodeStyles.ButtonLabelsStyling);

        var firstNodeNum = new ModelNode(_firstNumTexture);
        var secondNodeNum = new ModelNode(_secondNumTexture);
        firstNodeNum.Style.Color = ConsoleColor.White;
        secondNodeNum.Style.Color = ConsoleColor.White;
        firstNodeNum.Texture.ZIndex = 10;
        secondNodeNum.Texture.ZIndex = 10;

        var attackResultNode = new ModelNode(new Texture(firstNodeNum.Texture.Width + secondNodeNum.Texture.Width + 1, 4));
        attackResultNode.AddChild(firstNodeNum);
        attackResultNode.AddChild(secondNodeNum);
        attackResultNode.ApplyStyle(style =>
        {
            style.Display = Display.Flex;
            style.FlexPath = FlexPath.FlexRow;
            style.JustifyContent = FlexPosition.SpaceBetween;
        });

        attackOuterNode.AddChild(attackInfoNode);
        attackOuterNode.AddChild(attackResultNode);
        attackOuterNode.ApplyStyle(style =>
        {
            style.Position = TerminaCore.DOMCore.Enums.Position.Absolute;
            style.Display = Display.Flex;
            style.FlexPath = FlexPath.FlexColumn;
            style.FlexPosition = FlexPosition.Center;
            style.JustifyContent = FlexPosition.SpaceBetween;
            style.Y = 6;
            style.X = -GAP;
        });

        // 

        _windowNode.AddChild(windowHeader);
        _windowNode.AddChild(entityTextures);
        _windowNode.AddChild(attackOuterNode);
        _windowNode.ApplyStyle(style =>
        {
            style.Display = Display.Flex;
            style.FlexPath = FlexPath.FlexColumn;
            style.FlexPosition = FlexPosition.Center;
            style.JustifyContent = FlexPosition.SpaceBetween;
            style.BackgroundColor = ConsoleColor.Black;
        });

        body.AddChild(_windowNode);
        body.ApplyStyle(style =>
        {
            style.Display = Display.Flex;
            style.FlexPath = FlexPath.FlexColumn;
            style.FlexPosition = FlexPosition.Center;
            style.JustifyContent = FlexPosition.Center;
        });

        body.UpdateStyleBFS();
    }

    private void UpdateColors()
    {
        ConsoleColor? heroColor = _activeHeroEntity.Value!.HeroCivilizationBag.CivilizationColor;
        ConsoleColor? enemyColor = _activeHeroEntity.Value!.EnemyCivilizationBag.CivilizationColor;

        _heroNameTexture.ForegroundColor = heroColor;
        _enemyNameTexture.ForegroundColor = enemyColor;

        _heroTexture.ForegroundColor = heroColor;
        _enemyTexture.ForegroundColor = enemyColor;
    }
}