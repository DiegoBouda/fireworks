using System.Drawing;
using Microsoft.Xna.Framework.Graphics;
using DrawingLibrary.Graphics;

using Microsoft.Xna.Framework.Input;


namespace DrawingLibrary.Input;

public class CustomMouse : ICustomMouse
{

    private static CustomMouse? _instance;
    private MouseState _currentState;
    private MouseState _previousState;

    public CustomMouse()
    {
        _currentState = Mouse.GetState();
        _previousState = _currentState;
    }
    
    public static CustomMouse Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new CustomMouse();
            }
            return _instance;
        }
    }   

    /// <summary>
    /// Current mouse position with respect to the window
    /// </summary>
    public Microsoft.Xna.Framework.Point WindowPosition => _currentState.Position;

    /// <summary>
    /// Converts the current mouse position to its relative position in the provided screen.
    /// Note, if the position is outside the area of the screen, the method returns null
    /// </summary>
    /// <param name="screen">The screen whose coordinate system the point must be converted to.</param>
    /// <returns>The converted point with respect to the screens coordinate system</returns>
    public Microsoft.Xna.Framework.Vector2? GetScreenPosition(IScreen screen)
    {
        Microsoft.Xna.Framework.Rectangle dest = screen.CalculateDestinationRectangle();

        int mouseX = _currentState.X;
        int mouseY = _currentState.Y;

        if (mouseX < dest.X || mouseX > dest.X + dest.Width ||
            mouseY < dest.Y || mouseY > dest.Y + dest.Height)
            return null;

        float relativeX = (float)(mouseX - dest.X) / dest.Width;
        float relativeY = (float)(mouseY - dest.Y) / dest.Height;

        return new Microsoft.Xna.Framework.Vector2(relativeX * screen.Width, relativeY * screen.Height);
    }    
    public bool IsLeftButtonClicked()
    {
        return _currentState.LeftButton == ButtonState.Pressed && _previousState.LeftButton == ButtonState.Released;
    }
    public bool IsLeftButtonDown()
    {
        return _currentState.LeftButton == ButtonState.Pressed;
    }
    public bool IsLeftButtonUp()
    {
        return _currentState.LeftButton == ButtonState.Released;
    }
    public bool IsMiddleButtonClicked()
    {
        return _currentState.MiddleButton == ButtonState.Pressed && _previousState.MiddleButton == ButtonState.Released;
    }
    public bool IsMiddleButtonDown()
    {
        return _currentState.MiddleButton == ButtonState.Pressed;
    }
    public bool IsRightButtonClicked()
    {
        return _currentState.RightButton == ButtonState.Pressed && _previousState.RightButton == ButtonState.Released;
    }
    public bool IsRightButtonDown()
    {
        return _currentState.RightButton == ButtonState.Pressed;
    }

    /// <summary>
    /// Updates the states of the mouse. Needs to be called in an update loop
    /// </summary>
    public void Update()
    {
        _previousState = _currentState;
        _currentState = Mouse.GetState();
    }

}