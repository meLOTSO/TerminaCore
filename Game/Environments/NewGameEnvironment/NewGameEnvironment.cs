using System;
using System.Collections.Generic;
using System.Linq;
using Game.Display;
using Game.Display.Enums;
using Game.Entities.Civilizations;
using Game.Entities.Civilizations.Enums;
using Game.Entities.Civilizations.Factories;
using Game.Textures;
using Game.Tools;
using Game.Tools.Abstract;
using Game.Enums;
using TerminaCore.DOMCore;
using TerminaCore.DOMCore.Enums;
using TerminaCore.GameCore.Abstract.GameBasicFunctional;
using TerminaCore.GameCore.Contexts;
using TerminaCore.GameCore.Extensions;
using TerminaCore.Graphics;
using TerminaCore.Graphics.Style;

public class NewGameEnvironment : GameEnvironmentBase, IDrawable, IControl, IUpdateable
{
    private Texture _bg = null!;
    private Texture _map = null!;
    private CivilizationsInterfaceBuilder _civilizationsInterfaceBuilder = new();
    private CivilizationsInterface _civInterf = new CivilizationsInterface();
    private int _civilizationsCount = 0;
    private bool _inputAvailable = true;
    private ModelNode _appliedCivilizations = new(new Texture(0, 0));

    private readonly Dictionary<CivilizationType, ConsoleColor> _civColors = new()
    {
        { CivilizationType.Elf, ConsoleColor.Magenta },
        { CivilizationType.Human, ConsoleColor.Blue },
        { CivilizationType.Ork, ConsoleColor.DarkGreen },
        { CivilizationType.Vampyr, ConsoleColor.Red }
    };

    private readonly Texture _labelExit = new("[Escape] to exit");
    private readonly Texture _labelApply = new("[A]pply");
    private readonly Texture _labelStart = new("[S]tart");
    private readonly Texture _labelSelectedCivs = new("Выбранные цивилизации:");

    private readonly List<IndexatorBag<IControl>> _controls = [];
    private Output _output = null!;

    public Input Input { get; } = new("ИМЯ:", 16);
    public Option<CivilizationType> Option { get; } = new("ВЫБРАТЬ ЦИВИЛИЗАЦИЮ");

    public Indexator<IndexatorBag<IControl>> TabIndexator { get; }

    public NewGameEnvironment()
    {
        TabIndexator = new(_controls);

        _controls.Add(new IndexatorBag<IControl>(Input, InputInHandler, InputOutHandler));
        _controls.Add(new IndexatorBag<IControl>(Option, OptionInHandler, OptionOutHandler));

        TabIndexator.OnIndexIn += tag => tag.ApplyOnIndexIn();
        TabIndexator.OnIndexOut += tag => tag.ApplyOnIndexOut();

        Input.InputTexture.ForegroundColor = ConsoleColor.DarkRed;
        Input.DisableCharColor = ConsoleColor.DarkRed;

        Option.AddSelect("Люди", CivilizationType.Human);
        Option.AddSelect("Эльфы", CivilizationType.Elf);
        Option.AddSelect("Орки", CivilizationType.Ork);
        Option.AddSelect("Вампиры", CivilizationType.Vampyr);
        Option.MaxSelectedSelects = 1;

        Option.SetColorsForLabel(false, ConsoleColor.Gray, ConsoleColor.DarkGray);
        Option.SetColorsForLabel(true, ConsoleColor.Gray, ConsoleColor.DarkGray);
        Option.SetColorsForSelected(false, ConsoleColor.DarkGray, null);
        Option.SetColorsForSelected(true, ConsoleColor.DarkRed, null);
        Option.SetColorsForFocusSelect(true, ConsoleColor.Red, null);

        Option.Close();
    }

    private void InputInHandler(IControl control)
    {
        Input.ShowBlick = true;
        _inputAvailable = true;
    }

    private void InputOutHandler(IControl control)
    {
        Input.ShowBlick = false;
        _inputAvailable = false;
    }

    private void OptionInHandler(IControl control)
    {
        Option.LabelTexture.ForegroundColor = ConsoleColor.Gray;
        Option.LabelTexture.BackgroundColor = ConsoleColor.Black;
        Option.Open();
    }

    private void OptionOutHandler(IControl control)
    {
        Option.LabelTexture.ForegroundColor = Option.LabelNonActiveColor;
        Option.LabelTexture.BackgroundColor = Option.LabelNonActiveBgColor;
        Option.Close();
    }

    public void Update(UpdateContext context)
    {
        Input.Update(context);
    }

    public void OnKeyPress(ControlContext controlContext)
    {
        _output.Hide();

        if (controlContext.Key == ConsoleKey.Tab)
        {
            TabIndexator.TryNextIndex();
            return;
        }

        if (controlContext.Key == ConsoleKey.Escape && !Option.IsActive)
        {
            GameContext.SetState(GameState.Menu);
            return;
        }

        if (controlContext.Key == ConsoleKey.A && !_inputAvailable && ApplyAvailable())
        {
            InitializeCivilization();
            return;
        }

        if (controlContext.Key == ConsoleKey.S && !_inputAvailable && StartAvailable())
        {
            _civInterf = _civilizationsInterfaceBuilder.Build();
            GameContext.Entities.ReplaceEntity<CivilizationsInterface>(_civInterf);
            GameContext.SetState(GameState.CivilizationMenu);
            return;
        }

        TabIndexator.GetCurrentValueOrDefault()?.Value.OnKeyPress(controlContext);
    }

    public void Draw(DrawContext context)
    {
        context.Draw(_bg);
        context.Draw(_map);
        Input.Draw(context);
        Option.Draw(context);

        if (_civilizationsCount > 0)
        {
            context.Draw(_labelSelectedCivs);
            _appliedCivilizations.ForEachBFS(n =>
            {
                if (n != _appliedCivilizations)
                    context.Draw(n.Texture);
            });
        }

        if (!Option.IsActive)
            context.Draw(_labelExit);
        if (!_inputAvailable && ApplyAvailable())
            context.Draw(_labelApply);
        if (!_inputAvailable && StartAvailable())
            context.Draw(_labelStart);

        _output.Draw(context);
    }

    public override void Initialize(GameContext context)
    {
        base.Initialize(context);

        var canvas = context.GetCanvasRequired();

        _bg = new Texture(canvas.Width, canvas.Height, backgroundColor: ConsoleColor.Gray) { IgnoreSet = [] };
        _map = MapTextures.GetGround(canvas.Width, canvas.Height, '.', ConsoleColor.DarkGray, null, 800, Game.Enums.RenderType.Stack);
        _output = new Output(canvas.Width - 2, 2);

        var rootModel = new ModelNode(_bg);
        var inputModel = new ModelNode(Input.InputTexture);
        var optionModel = new ModelNode(Option.LabelTexture);
        var outputModel = new ModelNode(_output.Texture);

        var exitModel = new ModelNode(_labelExit);
        var nextModel = new ModelNode(_labelApply);
        var startModel = new ModelNode(_labelStart);

        var nextAndStartDivModel = new ModelNode(new Texture(_labelApply.Width + _labelStart.Width + 4, 1));
        nextAndStartDivModel.AddChild(startModel);
        nextAndStartDivModel.AddChild(nextModel);

        var availableBtns = new ModelNode(new Texture(canvas.Width - 4, 1));
        availableBtns.AddChild(exitModel);
        availableBtns.AddChild(nextAndStartDivModel);

        var civLabel = new ModelNode(_labelSelectedCivs);
        var civInfos = new ModelNode(new Texture(Input.MaxLength + _labelSelectedCivs.Width, 5));
        civInfos.AddChild(civLabel);
        civInfos.AddChild(_appliedCivilizations);

        rootModel.AddChild(inputModel);
        rootModel.AddChild(optionModel);
        rootModel.AddChild(outputModel);
        rootModel.AddChild(availableBtns);
        rootModel.AddChild(civInfos);

        outputModel.ApplyStyle(style =>
        {
            style.Position = TerminaCore.DOMCore.Enums.Position.Absolute;
            style.X = 1;
            style.Y = 1;
            style.Color = ConsoleColor.Red;
        });

        availableBtns.ApplyStyle(style =>
        {
            style.Position = TerminaCore.DOMCore.Enums.Position.Absolute;
            style.X = 1;
            style.Y = canvas.Height - 2;
            style.Display = Display.Flex;
            style.FlexPath = FlexPath.FlexRow;
            style.JustifyContent = FlexPosition.SpaceBetween;
        });

        nextAndStartDivModel.ApplyStyle(style =>
        {
            style.Display = Display.Flex;
            style.FlexPath = FlexPath.FlexRow;
            style.JustifyContent = FlexPosition.SpaceBetween;
        });

        civInfos.ApplyStyle(style =>
        {
            style.Position = TerminaCore.DOMCore.Enums.Position.Absolute;
            style.X = 1;
            style.Y = (canvas.Height - civInfos.Texture.Height) / 2;
            style.Display = Display.Flex;
            style.FlexPath = FlexPath.FlexColumn;
            style.Color = ConsoleColor.DarkGray;
        });

        rootModel.ApplyStyle(style =>
        {
            style.Display = Display.Flex;
            style.FlexPath = FlexPath.FlexColumn;
            style.FlexPosition = FlexPosition.Center;
            style.JustifyContent = FlexPosition.Center;
        });

        inputModel.ApplyStyle(style =>
        {
            style.Y = -4;
        });

        _appliedCivilizations.ApplyStyle(style =>
        {
            style.Display = Display.Flex;
            style.FlexPath = FlexPath.FlexColumn;
        });

        rootModel.UpdateStyleBFS();

        Input.InputMargin = 0;
        Input.SetLabelPosition(PositionOverEntity.TopCenter);

        foreach (var c in _controls)
        {
            c.ApplyOnIndexOut();
        }
        TabIndexator.Reset();
        TabIndexator.GetCurrentValueOrDefault()?.ApplyOnIndexIn();

        context.Entities.TryReleaseEntity(_civInterf);

        InitializeMap(context);
    }

    public void InitializeCivilization()
    {
        var select = this.Option.Selects.FirstOrDefault(s => s.IsSelected);
        string input = Input.GetText();

        if (select is null && string.IsNullOrWhiteSpace(input))
        {
            _output.Write("Цивилизация и имя цивилизации не выбраны.");
            return;
        }
        if (select is null)
        {
            _output.Write("Цивилизация не выбрана.");
            return;
        }
        if (string.IsNullOrWhiteSpace(input))
        {
            _output.Write("Имя цивилизации не задано.");
            return;
        }

        string trimmedName = input.Trim();

        _civilizationsInterfaceBuilder.AddCivilization(
            select.Text,
            () => CivilizationModelsFactory.CreateModel(select.Value),
            _civColors[select.Value]);

        _civilizationsCount++;

        ModelNode appliedCivil = new ModelNode(new Texture($"[{select.Text}] {trimmedName}", foregroundColor: _civColors[select.Value]));
        _appliedCivilizations.AddChild(appliedCivil);
        _appliedCivilizations.UpdateStyleBFS();

        Input.Clear();
        this.Option.RemoveSelect(select);
        this.Option.Reset();

        foreach (var c in _controls)
        {
            c.ApplyOnIndexOut();
        }
        TabIndexator.Reset();
        TabIndexator.GetCurrentValueOrDefault()?.ApplyOnIndexIn();
    }

    private void InitializeMap(GameContext context)
    {
        var canvas = context.GetCanvasRequired();
        var map = new ModelNode(MapTextures.GetSea(canvas.Width, canvas.Height));

        ModelNode ground = new(MapTextures.GetGround(canvas.Width, canvas.Height, ConsoleColor.DarkGreen, 2700, RenderType.Random));
        ground.Style.Position = TerminaCore.DOMCore.Enums.Position.Absolute;

        ModelNode nature = new(MapTextures.GetGround(canvas.Width, canvas.Height, ConsoleColor.White, 300, RenderType.Random));
        nature.Style.Position = TerminaCore.DOMCore.Enums.Position.Absolute;

        ModelNode snow = new(MapTextures.GetGround(canvas.Width, canvas.Height, ConsoleColor.DarkGray, 100, RenderType.Random));
        snow.Style.Position = TerminaCore.DOMCore.Enums.Position.Absolute;

        map.AddChild(ground);
        map.AddChild(nature);
        map.AddChild(snow);
        map.UpdateStyleBFS();

        context.Entities.TryReleaseEntity<MapNode>(new MapNode(map));
    }

    private bool ApplyAvailable() => _civilizationsCount < 4;
    private bool StartAvailable() => _civilizationsCount >= 2;
}