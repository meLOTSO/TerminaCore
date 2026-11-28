using Game.Entities;
using Game.Entities.Civilizations;
using Game.Environments;
using Game.Environments.DisplayInteractive;
using TerminaCore.GameCore.Builder;
using TerminaCore.GameCore.Extensions;
using TerminaCore.Graphics;

const int WINDOW_WIDTH = 120;
const int WINDOW_HEIGHT = 30;

var builder = new GameApplicationBuilder();

builder.Entities.UseEntity<CivilizationsInterface>();
builder.Entities.UseEntity<MapNode>();
builder.Entities.AddEntity<EntityForBuyBag>(new EntityForBuyBag());
builder.Entities.AddEntity<ActiveHero>(new ActiveHero());
builder.Entities.AddEntity<AviableHeroes>(new AviableHeroes());
builder.Entities.AddEntity<CivilizationWinInfo>(new CivilizationWinInfo());

builder.Services.AddASCIIGraphic(WINDOW_WIDTH, WINDOW_HEIGHT, backgroundColor: ConsoleColor.DarkRed);
builder.Services.AddDOMModel(services => services.GetServiceRequired<Canvas>());
builder.Services.AddStateMachine<GameState>(builder =>
{
    builder.AddValuesForState(GameState.Menu,
        GameScene.FromGameEnvironment<MenuEnvironment>(),
        GameScene.FromGameEnvironment<ClockEnvironment>());

    builder.AddValuesForState(GameState.NewGame, GameScene.FromGameEnvironment<NewGameEnvironment>());

    builder.AddValuesForState(GameState.CivilizationMenu, GameScene.FromGameEnvironment<CivilizationMenuEnvironment>());

    builder.AddValuesForState(GameState.CivilizationAttack, GameScene.FromGameEnvironment<CivilizationAttackEnvironment>());

    builder.AddValuesForState(GameState.CivilizationBuy, GameScene.FromGameEnvironment<CivilizationBuyEnvironment>());

    builder.AddValuesForState(GameState.CivilizationAddEntity, GameScene.FromGameEnvironment<CivilizationAddEntityEnvironment>());

    builder.AddValuesForState(GameState.HeroStep, GameScene.FromGameEnvironment<HeroStepEnvironment>());

    builder.AddValuesForState(GameState.HeroAttack, GameScene.FromGameEnvironment<HeroAttackEnvironment>());

    builder.AddValuesForState(GameState.TryAttackEnemy, GameScene.FromGameEnvironment<TryAttackEnemyEnvironment>());

    builder.AddValuesForState(GameState.CivilizationWin, GameScene.FromGameEnvironment<CivilizationWinEnvironment>());

    builder.AddValueForStates(
        GameScene.FromGameEnvironment<ActiveCivilizationBankCoreEnvironment>(),
        GameState.CivilizationMenu, GameState.CivilizationAttack, GameState.CivilizationAddEntity, GameState.HeroStep, GameState.HeroAttack, GameState.CivilizationBuy);

    builder.AddValueForStates(
        GameScene.FromGameEnvironment<CivilizationEntitiesDrawEnvironment>(),
        GameState.CivilizationMenu, GameState.CivilizationAttack, GameState.CivilizationAddEntity, GameState.HeroStep, GameState.HeroAttack);
});

var app = builder.Build();

app.UseASCIIGraphic();
app.UseStateMachine<GameState>();
app.UseDOMModel();

app.SetState(GameState.Menu);

app.Run();

