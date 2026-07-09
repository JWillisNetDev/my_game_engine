using System.Diagnostics;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

using test_game.Graphics;
using test_game.Input;
using test_game.World;

namespace test_game;

public class Game1 : Game
{
    private readonly GraphicsDeviceManager _graphics;
    protected Sprites Sprites { get; private set; } 
    protected Screen Screen { get; private set; }
    protected Camera MainCamera { get; private set; }

    PlayerCharacterEntity player = new();
    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        base.Initialize();

        Sprites = new Sprites(GraphicsDevice);
        Screen = new Screen(GraphicsDevice, 1280, 720);
        MainCamera = new Camera(Screen);
    }

    protected override void LoadContent()
    {
        player.LoadContent(Content);
    }

    protected override void Update(GameTime gameTime)
    {
        MyKeyboard kb = MyKeyboard.Instance;
        kb.Update(gameTime);
        MyMouse mouse = MyMouse.Instance;
        mouse.Update(gameTime);

        if (kb.IsKeyPressed(Keys.Escape))
        {
            Exit();
        }
        
        player.Update(gameTime);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        Screen.Set();
        
        GraphicsDevice.Clear(Color.CornflowerBlue);
        
        Sprites.Begin(camera: MainCamera);

        player.Draw(Sprites);
        
        Sprites.End();

        Screen.Unset();

        Screen.Present(Sprites);
        base.Draw(gameTime);
    }
}
