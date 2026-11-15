using Game.Entities.Civilizations;
using Game.Environments;
using Game.Environments.DisplayInteractive;
using TerminaCore.GameCore.Builder;
using TerminaCore.GameCore.Extensions;
using TerminaCore.Graphics;

var builder = new GameApplicationBuilder();

builder.Entities.UseEntity<CivilizationsInterface>();
builder.Entities.UseEntity<MapNode>();

builder.Services.AddASCIIGraphic(120, 30, backgroundColor: ConsoleColor.DarkRed);
builder.Services.AddDOMModel(services => services.GetServiceRequired<Canvas>());
builder.Services.AddStateMachine<GameState>(builder =>
{
    builder.AddValuesForState(GameState.Menu,
        GameScene.FromGameEnvironment<MenuEnvironment>(),
        GameScene.FromGameEnvironment<ClockEnvironment>());

    builder.AddValueForStates(GameScene.FromGameEnvironment<CursorEnvironment>(), GameState.Load);

    builder.AddValuesForState(GameState.NewGame, GameScene.FromGameEnvironment<NewGameEnvironment>());

    builder.AddValuesForState(GameState.CivilizationMenu, GameScene.FromGameEnvironment<CivilizationMenuEnvironment>());

    builder.AddValuesForState(GameState.CivilizationAttack, GameScene.FromGameEnvironment<CivilizationAttackEnvironment>());

    builder.AddValueForStates(
        GameScene.FromGameEnvironment<CivilizationsBankEnvironment>(),
        GameState.CivilizationMenu, GameState.CivilizationAttack, GameState.CivilizationBuild, GameState.CivilizationAddEntity, GameState.HeroStep);
});

var app = builder.Build();

app.UseASCIIGraphic();
app.UseStateMachine<GameState>();
app.UseDOMModel();

app.SetState(GameState.Menu);

app.Run();

