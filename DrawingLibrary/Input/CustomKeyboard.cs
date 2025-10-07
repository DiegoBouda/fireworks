using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
namespace DrawingLibrary.Input;

using System;
using System.Data;

public class CustomKeyboard : ICustomKeyboard
{
    private static CustomKeyboard? _instance;
    private KeyboardState _currentState;
    private KeyboardState _previousState;
    public CustomKeyboard()
    {
        _currentState = Keyboard.GetState();
        _previousState = _currentState;
    }
    
    public static CustomKeyboard Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new CustomKeyboard();
            }
            return _instance;
        }
    }

    /// <summary>
    /// Indicates if the key has been pressed.
    /// </summary>
    /// <param name="key">The key to check</param>
    /// <returns>If the key was clicked</returns>
    public bool IsKeyClicked(Keys key)
    {
        return _currentState.IsKeyDown(key) && !_previousState.IsKeyDown(key);
    }

    /// <summary>
    /// Indicates if the key is down
    /// </summary>
    /// <param name="key">The key to check</param>
    /// <returns>If the key is down</returns>
    public bool IsKeyDown(Keys key)
    {
        return _currentState.IsKeyDown(key);
    }
    /// <summary>
    /// Updates the status of the keyboard. Needs to be called in the update loop
    /// </summary>
    public void Update()
    {
        _previousState = _currentState;
        _currentState = Keyboard.GetState();
    }
}