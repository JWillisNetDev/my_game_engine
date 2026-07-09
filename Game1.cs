using System.Diagnostics;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

using test_game.Graphics;
using test_game.Input;

namespace test_game;

public class Game1 : Game
{
    private readonly GraphicsDeviceManager _graphics;
    protected Sprites Sprites { get; private set; } 
    protected Screen Screen { get; private set; }
    protected Camera MainCamera { get; private set; }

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

    SpriteAtlas s;
    protected override void LoadContent()
    {
        var tx = Content.Load<Texture2D>("assets/player/player-spritemap-v9");
        s = new SpriteAtlas(tx, 46, 50);
    }

    int lastTickSeconds = 0;
    int atlasIndex = 0;
    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        MyKeyboard.Instance.Update(gameTime);
        MyMouse.Instance.Update(gameTime);

        if (MyMouse.Instance.IsButtonPressed(MyMouse.MouseButton.Left))
        {
            Debug.WriteLine(
                $"Clicked at - Screen: {MyMouse.Instance.GetScreenPosition(Screen)}; World: {MyMouse.Instance.GetWorldPosition(MainCamera, Screen)}");
        }

        if (gameTime.TotalGameTime.Seconds != lastTickSeconds)
        {
            Debug.WriteLine("One second elapsed!");
            lastTickSeconds = gameTime.TotalGameTime.Seconds;
            s.SetIndex(++atlasIndex % s.SliceCount);
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        Screen.Set();
        
        GraphicsDevice.Clear(Color.CornflowerBlue);
        
        Sprites.Begin(camera: MainCamera);
        Sprites.Draw(s);
        Sprites.End();

        Screen.Unset();

        Screen.Present(Sprites);
        base.Draw(gameTime);
    }
}
