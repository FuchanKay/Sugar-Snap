using System.Collections.Generic;
using Microsoft.Xna.Framework.Input;

namespace Scripts.GameComponents;

public class KeyboardInputManager : IInputManager
{
    private readonly Dictionary<string, KeyStatus> InputKeyStateMap;
    public int MousePositionX => Mouse.GetState().Position.X;
    public int MousePositionY => Mouse.GetState().Position.Y;
    public KeyboardInputManager()
    {
        InputKeyStateMap = [];
    }

    public void Update()
    {
        foreach (var inputKeyState in InputKeyStateMap)
        {
            var keyState = inputKeyState.Value;
            keyState.Previous = keyState.Current;
            keyState.Current = Keyboard.GetState().IsKeyDown(keyState.Key);
        }
    }
    public bool IsHeld(string input)
    {
        if (InputKeyStateMap.TryGetValue(input, out KeyStatus keyState))
        {
            return keyState.Current;
        }
        return false;
    }

    public bool IsPressed(string input)
    {
        if (InputKeyStateMap.TryGetValue(input, out KeyStatus keyState))
        {
            return keyState.Current && !keyState.Previous;
        }
        return false;
    }

    public bool IsAnyPressed()
    {
        return Keyboard.GetState().GetPressedKeyCount() > 0;
    }

    public bool IsReleased(string input)
    {
        if (InputKeyStateMap.TryGetValue(input, out KeyStatus keyState))
        {
            return !keyState.Current && keyState.Previous;
        }
        return false;
    }

    public void MapInput(string input, int key)
    {
        var keyEnum = (Keys)key;
        if (!InputKeyStateMap.TryAdd(input, new KeyStatus(keyEnum)))
        {
            InputKeyStateMap[input] = new KeyStatus(keyEnum);
        }
    }

    public void ClearMapping()
    {
        InputKeyStateMap.Clear();
    }

}