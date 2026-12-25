using System;
using System.Collections.Generic;
using Game.Display;
using TerminaCore.Debug;
using TerminaCore.DOMCore;
using TerminaCore.DOMCore.Enums;
using TerminaCore.TerminaApplicationCore.Abstract.GameBasicFunctional;
using TerminaCore.TerminaApplicationCore.Contexts;
using TerminaCore.TerminaApplicationCore.Extensions;
using TerminaCore.Graphics;

public class MenuEnvironment : TerminaEnvironmentBase, IDrawable, IControl
{
    public Radio Radio { get; private set; }
    public ModelNode MenuNode { get; set; } = null!;

    public MenuEnvironment()
    {
        Radio = new Radio(12, 3);
    }

    public void OnKeyPress(ControlContext controlContext)
    {
        switch (controlContext.Key)
        {
            case ConsoleKey.UpArrow:
            case ConsoleKey.W:
                Radio.TryPrevIndex();
                break;

            case ConsoleKey.DownArrow:
            case ConsoleKey.S:
                Radio.TryNextIndex();
                break;

            case ConsoleKey.Enter:
                Radio.ClickFocusedButton();
                break;
        }
    }


    public void Draw(DrawContext context)
    {
        MenuNode.ForEachBFS(node => context.Draw(node.Texture));
    }

    public override void Initialize(TerminaApplicationContext context)
    {
        base.Initialize(context);
        Radio = new Radio(12, 3);

        var canvas = context.GetCanvasRequired();

        // Radio
        string[] btns = new string[2] { "[ ] New Game".PadRight(12), "[ ] Exit".PadRight(12) };

        Radio.AddButton(btns[0], () => context.SetState(GameState.NewGame));
        Radio.AddButton(btns[1], () => context.Stop());

        Radio.OnButtonFocusIn += (btn, i) =>
        {
            btn.Texture.SetSymbol(0, 1, '>');
            btn.Texture.ForegroundColor = ConsoleColor.DarkRed;
            btn.Texture.BackgroundColor = ConsoleColor.Gray;
        };
        Radio.OnButtonFocusOut += (btn, i) =>
        {
            btn.Texture.SetSymbol(0, 1, ' ');
            btn.Texture.ForegroundColor = ConsoleColor.Gray;
            btn.Texture.BackgroundColor = null;
        };
        for (int i = 1; i < Radio.Buttons.Count; i++)
            Radio.Buttons[i].FocusOut();
        Radio.Buttons[0].FocusIn();

        // Nodes

        MenuNode = new ModelNode(new Texture(canvas.Width, canvas.Height, ' ', null, ConsoleColor.DarkRed) { IgnoreSet = new() });

        var radioNode = new ModelNode(Radio.Texture);
        var radioButtonsNodes = Radio.Buttons.Select(btn => new ModelNode(btn.Texture));

        foreach (var rBtn in radioButtonsNodes) radioNode.AddChild(rBtn);
        MenuNode.AddChild(radioNode);

        // Style

        MenuNode.ApplyStyle(style =>
        {
            style.Display = Display.Flex;
            style.FlexPath = FlexPath.FlexColumn;
            style.JustifyContent = FlexPosition.Center;
            style.FlexPosition = FlexPosition.Center;
        });

        radioNode.ApplyStyle(style =>
        {
            style.Display = Display.Flex;
            style.FlexPath = FlexPath.FlexColumn;
            style.FlexPosition = FlexPosition.Start;
        });

        MenuNode.UpdateStyleBFS();
    }
}