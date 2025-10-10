using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using DrawingLibrary.Graphics;
using DrawingLibrary.Input;
using ShapeLibrary;
using System.Collections.Generic;
using Fireworks;
using System;

namespace FireworksSimulator;

public class FireworksSimulatorGame : Game
{
    private GraphicsDeviceManager _graphics;
    private IShapesRenderer _shapesRenderer;
    private ISpritesRenderer _renderer;
    private ICustomKeyboard _keyboard = CustomKeyboard.Instance;
    private ICustomMouse _mouse = CustomMouse.Instance;
    private IScreen _screen;
    private List<IShape> _shapes = new List<IShape>();
    private List<IParticle> _particles = new List<IParticle>();
    private Random _random = new Random();

    int _width = 50;
    int _height = 70;

    public FireworksSimulatorGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        Window.AllowUserResizing = true;

    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _screen = new Screen(1000, 1000, _graphics.GraphicsDevice);
        _renderer = new SpritesRenderer(_graphics.GraphicsDevice);
        _shapesRenderer = new ShapesRenderer(_graphics.GraphicsDevice);
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        // TODO: Add your update logic here

        _mouse.Update();
        _keyboard.Update();
        CheckMouseInput();

        for (int i = _particles.Count - 1; i >= 0; i--)
        {
            var particle = _particles[i];
            particle.ApplyGravity();
            particle.Update();

            if (particle.Done)
                _particles.RemoveAt(i);
        }

        base.Update(gameTime);
    }

    public void CheckMouseInput()
    {
        if (_mouse.IsLeftButtonClicked())
        {
            var position = _mouse.GetScreenPosition(_screen);
            if (position.HasValue)
            {
                var particle = ParticleFactory.CreateParticle(
                    position.Value.X,
                    position.Value.Y,
                    new Colour(0, 0, 255),
                    lifespan: 100
                );


                float vx = (float)(_random.NextDouble() * 20 - 10); 
                float vy = (float)(_random.NextDouble() * 20 - 10); 
                particle.ApplyVelocity(new Vector(vx, vy));

                _particles.Add(particle);
            }
        }

        if (_mouse.IsRightButtonClicked())
        {
            var position = _mouse.GetScreenPosition(_screen);
            if (position.HasValue)
            {
                var rectangle = ShapesFactory.CreateRectangle(position.Value.X, position.Value.Y, _width, _height, new Colour(0, 255, 0));
                _shapes.Add(rectangle);
            }
        }
        
        if (_mouse.IsMiddleButtonClicked())
        {
            var position = _mouse.GetScreenPosition(_screen);
            if (position.HasValue)
            {
                _shapes.Clear();
            }
        }
    }

    protected override void Draw(GameTime gameTime)
    {
        _screen.Set();
        GraphicsDevice.Clear(Color.CornflowerBlue);
        _shapesRenderer.Begin();
        foreach (var shape in _shapes)
        {
            _shapesRenderer.DrawShape(shape, 2f);
        }

        foreach (var particle in _particles)
        {
            _shapesRenderer.DrawShape(particle.Circle, 2f);
        }

        _shapesRenderer.End();
        _screen.UnSet();
        _screen.Present(_renderer, true);

        // TODO: Add your drawing code here

        base.Draw(gameTime);
    }
}
