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
    private FireworkEnvironment _environment = new FireworkEnvironment();
    private Texture2D _fadeTexture;
    private Texture2D _cannonTexture;
    private Vector2[] _cannonPositions = new Vector2[3];
    private RenderTarget2D _renderTarget;

    int _width = 50;
    int _height = 70;
    private bool _showCannons = false;  
    private float _cannonScale = 0.5f;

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
        _renderTarget = new RenderTarget2D(
            GraphicsDevice, 1400, 1000, false, SurfaceFormat.Color, DepthFormat.None, 0, RenderTargetUsage.PreserveContents);
        _screen = new Screen(_renderTarget);

        base.Initialize();
    }

    protected override void LoadContent()
    {

        _renderer = new SpritesRenderer(_graphics.GraphicsDevice);
        _shapesRenderer = new ShapesRenderer(_graphics.GraphicsDevice);
        _environment = new FireworkEnvironment();
        _fadeTexture = new Texture2D(GraphicsDevice, 1, 1);
        _fadeTexture.SetData(new[] { Color.White });
        _cannonTexture = Content.Load<Texture2D>("firework"); 

        int cannonCount = 3;
        int spacing = 50; 

        int scaledWidth = (int)(_cannonTexture.Width * _cannonScale);
        int scaledHeight = (int)(_cannonTexture.Height * _cannonScale);

        int startX = (_screen.Width - scaledWidth) / 4;
        int yPos = _screen.Height - scaledHeight; 

        for (int i = 0; i < cannonCount; i++)
        {
            _cannonPositions[i] = new Vector2(startX + i * (scaledWidth + spacing), yPos);
        }
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        // TODO: Add your update logic here

        _mouse.Update();
        _keyboard.Update();
        CheckMouseInput();
        CheckKeyboardInput();
        _environment.Update();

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
            var pos = _mouse.GetScreenPosition(_screen);
            if (pos.HasValue)
            {
                if (_showCannons)
                {
                    // Launch three fireworks from each cannon position
                    for (int i = 0; i < _cannonPositions.Length; i++)
                    {
                        var cannonPos = _cannonPositions[i];
                        
                        float scaledWidth = _cannonTexture.Width * _cannonScale;
                        float scaledHeight = _cannonTexture.Height * _cannonScale;
                        
                        float cannonCenterX = cannonPos.X + scaledWidth / 2f;
                        float cannonCenterY = cannonPos.Y;


                        var firework = FireworkFactory.CreateFirework(
                            _screen.Width,
                            _screen.Height,
                            cannonCenterX,
                            cannonCenterY,
                            new Colour(_random.Next(256), _random.Next(256), _random.Next(256)),
                            300, // Longer lifespan to reach target
                            new ExplosionPattern()
                        );

                        firework.LaunchToward(pos.Value.X, pos.Value.Y);
                        _environment.AddFirework(firework);
                    }
                }
                else
                {
                    // Original behavior when cannons are not shown
                    var firework = FireworkFactory.CreateRandomFirework(
                        _screen.Width,
                        _screen.Height
                    );

                    firework.LaunchToward(pos.Value.X, pos.Value.Y);
                    _environment.AddFirework(firework);
                }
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
    
    public void CheckKeyboardInput()
    {
        if (_keyboard.IsKeyClicked(Keys.Space))
        {
            var color = new Colour(
                _random.Next(256),
                _random.Next(256),
                _random.Next(256)
            );

            var firework = FireworkFactory.CreateRandomFirework(_screen.Width, _screen.Height);
            _environment.AddFirework(firework);
        }

        if (_keyboard.IsKeyClicked(Keys.R))
        {
            float startX = (float)_random.NextDouble() * _screen.Width;
            float startY = _screen.Height;

            var rectangle = ShapesFactory.CreateRectangle(0, 0, 70, 50, new Colour(255, 0, 0));

            var rectanglePattern = new ShapeExplosionPattern(rectangle);

            var firework = FireworkFactory.CreateFirework(
                _screen.Width,   
                _screen.Height,  
                startX,        
                startY,         
                new Colour(255,0,0),
                100,            
                rectanglePattern 
            );

            _environment.AddFirework(firework);
        }

        if (_keyboard.IsKeyClicked(Keys.C))
        {
            float startX = (float)_random.NextDouble() * _screen.Width;
            float startY = _screen.Height;

            var circle = ShapesFactory.CreateCircle(0, 0, _width / 2, new Colour(0, 0, 255));

            var circlePattern = new ShapeExplosionPattern(circle);

            var firework = FireworkFactory.CreateFirework(
                _screen.Width,   
                _screen.Height,  
                startX,          
                startY,          
                new Colour(0,0,255), 
                100,            
                circlePattern
            );

            _environment.AddFirework(firework);
        }

        if (_keyboard.IsKeyClicked(Keys.H))
        {
            float startX = (float)_random.NextDouble() * _screen.Width;
            float startY = _screen.Height;

            var arrow = ShapesFactory.CreateArrow(
                0,
                0,
                shaftWidth: 60,
                shaftHeight: 30,
                headWidth: 50,
                headHeight: 60,
                colour: new Colour(255, 165, 0) 
            );

            var arrowPattern = new ShapeExplosionPattern(arrow);

            var firework = FireworkFactory.CreateFirework(
                _screen.Width,
                _screen.Height,
                startX,
                startY,
                new Colour(255, 165, 0),
                100,
                arrowPattern
            );

            _environment.AddFirework(firework);
        }

        if (_keyboard.IsKeyClicked(Keys.L))
        {
            int fireworkCount = 10; 
            float screenWidth = _screen.Width;
            float screenHeight = _screen.Height;

            for (int i = 0; i < fireworkCount; i++)
            {
                float startX = screenWidth / 2 + (i - fireworkCount / 2) * 40;
                float startY = screenHeight;

                IShape shape = (i % 3) switch
                {
                    0 => ShapesFactory.CreateArrow(0, 0, 30, 20, 30, 35, new Colour(255, 165, 0)), 
                    1 => ShapesFactory.CreateCircle(0, 0, 20, new Colour(0, 0, 100)),               
                    2 => ShapesFactory.CreateRectangle(0, 0, 30, 15, new Colour(0, 255, 0)),       
                    _ => ShapesFactory.CreateCircle(0, 0, 20, new Colour(255, 255, 255))
                };

                var pattern = new ShapeExplosionPattern(shape);

                int lifespan = 60 + i * 30; 

                var color = (i % 3) switch
                {
                    0 => new Colour(255, 200, 0), 
                    1 => new Colour(0, 0, 150),  
                    2 => new Colour(0, 200, 50),  
                    _ => new Colour(255, 255, 255)
                };

                var firework = FireworkFactory.CreateFirework(
                    width: (int)screenWidth,
                    height: (int)screenHeight,
                    x: startX,
                    y: startY,
                    colour: color,
                    lifespan: lifespan,
                    pattern
                );

                firework.Launcher.ApplyVelocity(new Vector(0, -3.0f + i * 0.1f)); 

                _environment.AddFirework(firework);
            }
        }

        if (_keyboard.IsKeyClicked(Keys.X))
        {
            _showCannons = true; 
        }
    }

    protected override void Draw(GameTime gameTime)
    {
        _screen.Set();
        _renderer.Begin(true);
        _renderer.Draw(_fadeTexture, new Rectangle(0, 0, _screen.Width, _screen.Height), Color.Black * 0.1f);

        for (int i = 0; i < _cannonPositions.Length; i++)
        {
            if (_showCannons)
            {
                var pos = _cannonPositions[i];
                int scaleWidth  = (int)(_cannonTexture.Width * _cannonScale);
                int scaleHeight = (int)(_cannonTexture.Height * _cannonScale);

                var rect = new Rectangle(
                    (int)pos.X,
                    (int)pos.Y,
                    scaleWidth,
                    scaleHeight
                );
                _renderer.Draw(_cannonTexture, rect, Color.White);
            }
        }
        _renderer.End();
        _shapesRenderer.Begin();
        foreach (var shape in _shapes)
        {
            _shapesRenderer.DrawShape(shape, 2f);
        }

        foreach (var particle in _particles)
        {
            _shapesRenderer.DrawShape(particle.Circle, 2f);
        }

        foreach (var firework in _environment.Fireworks)
        {
            if (!firework.Exploded)
                _shapesRenderer.DrawShape(firework.Launcher.Circle, 2f);

            foreach (var particle in firework.Particles)
                _shapesRenderer.DrawShape(particle.Circle, 2f);
        }
       


        _shapesRenderer.End();
        _screen.UnSet();
        _screen.Present(_renderer, true);

        // TODO: Add your drawing code here

        base.Draw(gameTime);
    }
}
