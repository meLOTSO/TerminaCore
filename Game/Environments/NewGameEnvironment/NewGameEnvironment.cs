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
using TerminaCore.TerminaApplicationCore.Abstract.GameBasicFunctional;
using TerminaCore.TerminaApplicationCore.Contexts;
using TerminaCore.TerminaApplicationCore.Extensions;
using TerminaCore.Graphics;
using TerminaCore.Graphics.Style;
using TerminaCore.TerminaApplicationCore.Abstract;
using Game.Entities.Abstract;
using Game.Entities.Civilizations.Abstract;

public class NewGameEnvironment : TerminaEnvironmentBase, IDrawable, IControl, IUpdateable, IOpenEnvironment
{
    private Texture _bg = null!;
    private Texture _map = null!;
    private CivilizationsInterfaceBuilder _civilizationsInterfaceBuilder = new();
    private CivilizationsInterface _civInterf = new CivilizationsInterface();
    private int _civilizationsCount = 0;
    private bool _inputAvailable = true;
    private ModelNode _appliedCivilizations = new(new Texture(0, 0));
    private MapNode _initializedMap = null!;

    private readonly Dictionary<CivilizationType, ConsoleColor> _civColors = new()
    {
        { CivilizationType.Elf, ConsoleColor.Magenta },
        { CivilizationType.Human, ConsoleColor.Blue },
        { CivilizationType.Ork, ConsoleColor.DarkBlue },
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

        ResetOption();
        Option.MaxSelectedSelects = 1;

        Option.SetColorsForLabel(false, ConsoleColor.Gray, ConsoleColor.DarkGray);
        Option.SetColorsForLabel(true, ConsoleColor.Gray, ConsoleColor.DarkGray);
        Option.SetColorsForSelected(false, ConsoleColor.DarkGray, null);
        Option.SetColorsForSelected(true, ConsoleColor.DarkRed, null);
        Option.SetColorsForFocusSelect(true, ConsoleColor.Red, null);

        Option.Close();
    }

    private void ResetOption()
    {
        Option.RemoveSelect("Люди");
        Option.RemoveSelect("Эльфы");
        Option.RemoveSelect("Орки");
        Option.RemoveSelect("Вампиры");
        Option.AddSelect("Люди", CivilizationType.Human);
        Option.AddSelect("Эльфы", CivilizationType.Elf);
        Option.AddSelect("Орки", CivilizationType.Ork);
        Option.AddSelect("Вампиры", CivilizationType.Vampyr);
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
            TerminaApplicationContext.SetState(GameState.Menu);
            return;
        }

        if (controlContext.Key == ConsoleKey.A && !_inputAvailable && ApplyAvailable())
        {
            InitializeCivilization();
            return;
        }

        if (controlContext.Key == ConsoleKey.S && !_inputAvailable && StartAvailable())
        {
            ApplyCivilizations();
            TerminaApplicationContext.SetState(GameState.CivilizationMenu);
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

    public void OnOpen()
    {
        _civilizationsInterfaceBuilder = new();
        Input.Clear();
        ResetOption();
        Option.Reset();
        Option.Close();

        _civilizationsCount = 0;
        _output.Hide();

        while (_appliedCivilizations.Childs.Count > 0)
            _appliedCivilizations.RemoveChild(_appliedCivilizations.Childs[0]);

        foreach (var c in _controls)
            c.ApplyOnIndexOut();

        TabIndexator.Reset();
        TabIndexator.GetCurrentValueOrDefault()?.ApplyOnIndexIn();

        InitializeMap(TerminaApplicationContext);
    }

    public override void Initialize(TerminaApplicationContext context)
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

    private void ApplyCivilizations()
    {
        _civInterf = _civilizationsInterfaceBuilder.Build();

        foreach (var bag in _civInterf.CivilizationBags)
        {
            bag.CivilizationModel.BankCore.IntentionToSummarize(bag.CivilizationModel.King.SummarizeValue);
            bag.CivilizationModel.BankCore.ApplyIntention();
        }

        InitAviableHeroes(_civInterf);
        CivilizationKingDieRulesApply(_civInterf);
        TerminaApplicationContext.Entities.ReplaceEntity<CivilizationsInterface>(_civInterf);
        SetKingsRandomPositions();
    }

    private void CivilizationKingDieRulesApply(CivilizationsInterface civilizationsInterface)
    {
        civilizationsInterface.OnKingDie += (model, king) =>
        {
            model.ClearEntities();
            if (--_civilizationsCount == 1)
            {
                OpenWinPage(civilizationsInterface.CivilizationBags.First());
            }
        };
    }

    private void OpenWinPage(CivilizationBag bag)
    {
        TerminaApplicationContext.Entities.ReplaceEntity<CivilizationWinInfo>(new CivilizationWinInfo(bag));
        TerminaApplicationContext.SetState(GameState.CivilizationWin);
    }

    private void InitAviableHeroes(CivilizationsInterface civilizationsInterface)
    {
        var ha = new AviableHeroes(civilizationsInterface);

        ha.OnRemove += hero =>
        {
            hero.BackgroundColor = ConsoleColor.DarkGray;
        };

        TerminaApplicationContext.Entities.ReplaceEntity<AviableHeroes>(ha);

        civilizationsInterface.OnCivilizationChange += value =>
        {
            ConsoleColor? defaultBgColor = value.Prev.CivilizationModel.GetHero(HeroType.Warrior).BackgroundColor;

            foreach (var hero in value.Prev.CivilizationModel.Heroes)
            {
                hero.BackgroundColor = defaultBgColor;
            }
        };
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
            trimmedName,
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

    private void InitializeMap(TerminaApplicationContext context)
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

        var mapNode = new MapNode(map);
        context.Entities.ReplaceEntity<MapNode>(mapNode);
        _initializedMap = mapNode;

        map.Texture.ZIndex = -10;
        ground.Texture.ZIndex = -9;
        nature.Texture.ZIndex = -8;
        snow.Texture.ZIndex = -7;
    }

    private void SetKingsRandomPositions()
    {
        int width = _initializedMap.Map.Texture.Width;
        int height = _initializedMap.Map.Texture.Height;

        const int marginX = 6;
        const int marginY = 3;

        var landIndices = new List<int>();

        for (int i = 0; i < _initializedMap.MapBuffer.Length; i++)
        {
            if (!_initializedMap.MapBuffer[i]) continue;

            int x = i % width;
            int y = i / width;

            if (x >= marginX && x < width - marginX &&
                y >= marginY && y < height - marginY)
            {
                landIndices.Add(i);
            }
        }

        var bags = _civInterf.CivilizationBags;

        if (landIndices.Count < bags.Count)
        {
            landIndices.Clear();
            for (int i = 0; i < _initializedMap.MapBuffer.Length; i++)
            {
                if (_initializedMap.MapBuffer[i])
                    landIndices.Add(i);
            }
        }

        if (landIndices.Count < bags.Count)
            throw new InvalidOperationException("На карте недостаточно суши для размещения всех королей.");

        var span = System.Runtime.InteropServices.CollectionsMarshal.AsSpan(landIndices);
        Random.Shared.Shuffle(span);

        for (int i = 0; i < bags.Count; i++)
        {
            int index = landIndices[i];
            int x = index % width;
            int y = index / width;

            bags[i].CivilizationModel.King.SetXY(x, y);
            bags[i].CivilizationModel.King.StepAreaTexture.BackgroundColor = bags[i].CivilizationColor;
            bags[i].CivilizationModel.King.StepAreaTexture.ZIndex = -1;
            bags[i].CivilizationModel.King.DamageAreaTexture.BackgroundColor = bags[i].CivilizationColor;
            bags[i].CivilizationModel.King.DamageAreaTexture.ZIndex = -1;
        }
    }

    private bool ApplyAvailable() => _civilizationsCount < 4;
    private bool StartAvailable() => _civilizationsCount >= 2;
}