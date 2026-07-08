using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

using test_game.Graphics;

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

    Texture2D testTx;
    protected override void LoadContent()
    {
        testTx = Content.Load<Texture2D>("assets/player/player-spritemap-v9");
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        // TODO: Add your update logic here

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        Screen.Set();
        
        GraphicsDevice.Clear(Color.CornflowerBlue);
        
        Sprites.Begin(camera: MainCamera);
        Sprites.Draw(testTx, Vector2.Zero, Color.White);
        Sprites.End();

        Screen.Unset();

        Screen.Present(Sprites);
        base.Draw(gameTime);
    }
}
