using Game.Entities;
using Game.Entities.Civilizations;
using Game.Environments;
using Game.Environments.DisplayInteractive;
using TerminaCore.TerminaApplicationCore.Builder;
using TerminaCore.TerminaApplicationCore.Extensions;
using TerminaCore.Graphics;

const int WINDOW_WIDTH = 120;
const int WINDOW_HEIGHT = 30;

var builder = new TerminaApplicationBuilder();

builder.Entities.AddEntity(new CivilizationsInterface());
builder.Entities.AddEntity(new MapNode());
builder.Entities.UseEntity<CivilizationMenuEnvironment>();

builder.Entities.AddEntity<EntityForBuyBag>(new EntityForBuyBag());
builder.Entities.AddEntity<ActiveHero>(new ActiveHero());
builder.Entities.AddEntity<AviableHeroes>(new AviableHeroes());
builder.Entities.AddEntity<CivilizationWinInfo>(new CivilizationWinInfo());

builder.Services.AddASCIIGraphic(WINDOW_WIDTH, WINDOW_HEIGHT, backgroundColor: ConsoleColor.DarkRed);
builder.Services.AddDOMModel(services => services.GetServiceRequired<Canvas>());
builder.Services.AddStateMachine<GameState>(builder =>
{
    builder.AddValuesForState(GameState.Menu,
        Scene.FromEnvironment<MenuEnvironment>(),
        Scene.FromEnvironment<ClockEnvironment>());

    builder.AddValuesForState(GameState.NewGame, Scene.FromEnvironment<NewGameEnvironment>());

    builder.AddValuesForState(GameState.CivilizationMenu, Scene.FromEnvironment<CivilizationMenuEnvironment>());

    builder.AddValuesForState(GameState.CivilizationAttack, Scene.FromEnvironment<CivilizationAttackEnvironment>());

    builder.AddValuesForState(GameState.CivilizationBuy, Scene.FromEnvironment<CivilizationBuyEnvironment>());

    builder.AddValuesForState(GameState.CivilizationAddEntity, Scene.FromEnvironment<CivilizationAddEntityEnvironment>());

    builder.AddValuesForState(GameState.HeroStep, Scene.FromEnvironment<HeroStepEnvironment>());

    builder.AddValuesForState(GameState.HeroAttack, Scene.FromEnvironment<HeroAttackEnvironment>());

    builder.AddValuesForState(GameState.TryAttackEnemy, Scene.FromEnvironment<TryAttackEnemyEnvironment>());

    builder.AddValuesForState(GameState.CivilizationWin, Scene.FromEnvironment<CivilizationWinEnvironment>());

    builder.AddValueForStates(
        Scene.FromEnvironment<ActiveCivilizationBankCoreEnvironment>(),
        GameState.CivilizationMenu, GameState.CivilizationAttack, GameState.CivilizationAddEntity, GameState.HeroStep, GameState.HeroAttack, GameState.CivilizationBuy);

    builder.AddValueForStates(
        Scene.FromEnvironment<CivilizationEntitiesDrawEnvironment>(),
        GameState.CivilizationMenu, GameState.CivilizationAttack, GameState.CivilizationAddEntity, GameState.HeroStep, GameState.HeroAttack);
});

var app = builder.Build();

app.UseASCIIGraphic();
app.UseStateMachine<GameState>();
app.UseDOMModel();

app.SetState(GameState.Menu);

app.Run();

