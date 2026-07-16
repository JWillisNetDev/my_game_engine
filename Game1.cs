using System.Diagnostics;

using Microsoft.Xna.Framework.Input;

using R3;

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
    protected InputSystem Input { get; private set; }
    protected DisposableBag Bag;

    PlayerCharacterEntity player = new();

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        Window.AllowUserResizing = true;

        Components.Add(new ObservableSystemComponent(this));
    }

    protected override void Initialize()
    {
        base.Initialize();

        Sprites = new Sprites(GraphicsDevice);
        Screen = new Screen(GraphicsDevice, Window, 1280, 720);
        MainCamera = new Camera(Screen);
        Input = new InputSystem();

        Input.Keyboard.OnKeyPressed(Keys.Escape).Subscribe(_ => Exit()).AddTo(ref Bag);
        Input.Mouse.OnLeftButtonPressed().Subscribe(_ =>
        {   
            var screenPos = Input.Mouse.GetScreenPosition(Screen);
            var worldPos = Input.Mouse.GetWorldPosition(Screen, MainCamera);
            Debug.WriteLine("Screen Pos: {0}\nWorld Pos: {1}", screenPos, worldPos);
        }).AddTo(ref Bag);
        player.Initialize(Input);
    }

    protected override void LoadContent()
    {
        player.LoadContent(Content);
    }

    protected override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        player.Update(gameTime, Input);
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

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            Bag.Dispose();
            Input.Dispose();
        }

        base.Dispose(disposing);
    }
}
