using Microsoft.Xna.Framework.Input;
using Scripts.GameComponents;
namespace Scripts.Game;

public class InputLoader (IInputManager buttonManager, IInputManager mouseManager)
{
    private IInputManager ButtonInput { get; } = buttonManager;
    private IInputManager MouseInput { get; } = mouseManager;

    public void MapDefaultInputs()
    {
        MapDefaultKeyInputs();
        MapDefaultMouseInputs();
    }

    private void MapDefaultKeyInputs()
    {
        ButtonInput.MapInput(InputNames.MoveNorth, (int)Keys.W);
        ButtonInput.MapInput(InputNames.MoveEast, (int)Keys.D);
        ButtonInput.MapInput(InputNames.MoveSouth, (int)Keys.S);
        ButtonInput.MapInput(InputNames.MoveWest, (int)Keys.A);
        ButtonInput.MapInput(InputNames.MoveNorthAlt, (int)Keys.Up);
        ButtonInput.MapInput(InputNames.MoveEastAlt, (int)Keys.Right);
        ButtonInput.MapInput(InputNames.MoveSouthAlt, (int)Keys.Down);
        ButtonInput.MapInput(InputNames.MoveWestAlt, (int)Keys.Left);

        ButtonInput.MapInput(InputNames.ChangeLevel, (int)Keys.B);
        ButtonInput.MapInput(InputNames.RotatePaintBrush, (int)Keys.R);

        ButtonInput.MapInput(InputNames.LCtrl, (int)Keys.LeftControl);
        ButtonInput.MapInput(InputNames.LShift, (int)Keys.LeftShift);

        ButtonInput.MapInput(InputNames.ToggleObjectView, (int)Keys.H);
        ButtonInput.MapInput(InputNames.FogOverride, (int)Keys.Y);

        ButtonInput.MapInput(InputNames.Snap, (int)Keys.F);

        ButtonInput.MapInput(InputNames.ExitGame, (int)Keys.Q);
        ButtonInput.MapInput(InputNames.Resume, (int)Keys.Escape);
        ButtonInput.MapInput(InputNames.ResetGame, (int)Keys.R);
        ButtonInput.MapInput(InputNames.ResetLevel, (int)Keys.R);

        ButtonInput.MapInput(InputNames.ObjectPaintBrushMode, (int)Keys.P);
        ButtonInput.MapInput(InputNames.EraserBrushMode, (int)Keys.E);
        ButtonInput.MapInput(InputNames.TileBrushMode, (int)Keys.T);
        ButtonInput.MapInput(InputNames.CycleBrushLeft, (int)Keys.A);
        ButtonInput.MapInput(InputNames.CycleBrushRight, (int)Keys.D);
        ButtonInput.MapInput(InputNames.PlayLevel, (int)Keys.M);

        ButtonInput.MapInput(InputNames.Undo, (int)Keys.Z);
        ButtonInput.MapInput(InputNames.Redo, (int)Keys.Y);

        ButtonInput.MapInput(InputNames.PickItem, (int)Keys.G);
        ButtonInput.MapInput(InputNames.UseItem1, (int)Keys.D1);
        ButtonInput.MapInput(InputNames.UseItem2, (int)Keys.D2);
        ButtonInput.MapInput(InputNames.UseItem3, (int)Keys.D3);
    }

    private void MapDefaultMouseInputs()
    {
        MouseInput.MapInput(InputNames.Select, (int)MouseButtons.Left);
        MouseInput.MapInput(InputNames.EraserBrushMode, (int)MouseButtons.Right);
    }
}