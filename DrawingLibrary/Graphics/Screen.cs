using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
namespace DrawingLibrary.Graphics;
using System;

public class Screen : IScreen
{
    public int Height { get; private set; }
    public int Width { get; private set; }
    private RenderTarget2D _renderTarget;
    private GraphicsDevice _graphicsDevice;
    private bool _isSet = false;

    public Screen(int height, int width, GraphicsDevice graphicsDevice)
    {
        Height = height;
        Width = width;
        _graphicsDevice = graphicsDevice;

        _renderTarget = new RenderTarget2D(graphicsDevice, width, height);
    }

    public Screen(RenderTarget2D renderTarget)
    {
        Height = renderTarget.Height;
        Width = renderTarget.Width;
        _graphicsDevice = renderTarget.GraphicsDevice;
        _renderTarget = renderTarget;
    }

    public void Present(ISpritesRenderer spritesRenderer, bool textureFiltering = true)
    {
        if (spritesRenderer == null)
            throw new Exception("Sprites renderer is null");

        spritesRenderer.Begin(textureFiltering);
        
        Rectangle destination = CalculateDestinationRectangle();
        spritesRenderer.Draw(_renderTarget, destination, Color.White);

        spritesRenderer.End();
    }

    public void Set()
    {
        if (_isSet)
            throw new Exception("Screen is already set");
        _graphicsDevice.SetRenderTarget(_renderTarget);
        _isSet = true;
    }

    public void UnSet()
    {
        if (!_isSet)
            throw new Exception("Screen is already unset");
        _graphicsDevice.SetRenderTarget(null);
        _isSet = false;
    }

    public Rectangle CalculateDestinationRectangle()
    {
        int windowWidth = _graphicsDevice.Viewport.Width;
        int windowHeight = _graphicsDevice.Viewport.Height;

        float windowRatio = (float)windowWidth / windowHeight;
        float screenRatio = (float)Width / Height;

        int destWidth = windowWidth;
        int destHeight = windowHeight;
        int borderX = 0;
        int borderY = 0;

        if (windowRatio > screenRatio)
        {
            destWidth = (int)(windowHeight * screenRatio);
            borderX = (windowWidth - destWidth) / 2;
        }
        else if (windowRatio < screenRatio)
        {
            destHeight = (int)(windowWidth / screenRatio);
            borderY = (windowHeight - destHeight) / 2;
        }

        return new Rectangle(borderX, borderY, destWidth, destHeight);
    }

    public void Dispose()
    {
        throw new NotImplementedException();
    }
}