using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

//using Noughts_and_crosses_visual_representation.GamePlayer;

namespace Noughts_and_crosses_visual_representation;


public class Shape
{
    public Vector2 position;
    public Vector2 staticPosition;
    public int size, id;
    public Rectangle currentShape;
    public Color color;
    public Texture2D texture;
    public bool draggable, clickable;

    public Shape(int identifier, int inputSize, Color inputColor, float X, float Y, Texture2D InputTexture, bool isDraggable = false, bool isClickable = false)
    {
        id = identifier;
        position = new Vector2(X, Y);
        staticPosition = new Vector2(X, Y);
        size = inputSize;
        currentShape = new Rectangle((int)Math.Floor(position.X), (int)Math.Floor(position.Y), size, size);
        color = inputColor;
        draggable = isDraggable;
        clickable = isClickable;
        texture = InputTexture;
    }

    public void updateRectangle()
    {
        currentShape = new Rectangle((int)Math.Floor(position.X), (int)Math.Floor(position.Y), size, size);
    }
}


public class shapeManager
{
    public Dictionary<int, Shape> shapes;

    public shapeManager()
    {
        shapes = new Dictionary<int, Shape>();
    }

    public void makeNewShape(int identifier, int size, Color color, Texture2D texture, bool draggable = false, bool clickable = false, float X = 100.0f, float Y = 100.0f)
    {
        Shape newShape = new Shape(identifier, size, color, X, Y, texture, draggable, clickable);
        shapes.Add(identifier, newShape);
    }
}

public class ScreenManager
{
    public int screenHeight, screenWidth;
    public List<Vector2> shapePositions;
    public Rectangle gameBox;

    public ScreenManager(int h = 600, int w = 800)
    {
        screenHeight = h;
        screenWidth = w;

        shapePositions = new List<Vector2>();
        gameBox = new Rectangle(20, 10, 460, 460);
    }
}

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    public Texture2D _texture;
    public MouseState mouse;
    public shapeManager shapes;
    public int numShapes;
    public Dictionary<int, Texture2D> textureHandler;
    public float screenHeight, screenWidth;
    public GamePlayer gamePlayer;
    public ScreenManager screenManager;
    public int[] board;
    public int clickedButton;
    public bool playerTurn;
    public GamePiece[,] boardSample;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        mouse = new MouseState();
        shapes = new shapeManager();
        screenManager = new ScreenManager();
        numShapes = 0;
        board = new int[9];
        textureHandler = new Dictionary<int, Texture2D>();

        screenHeight = screenManager.screenHeight;
        screenWidth = screenManager.screenWidth;

        gamePlayer = new GamePlayer();

        clickedButton = -1;

        playerTurn = false;

    }

    protected override void Initialize()
    {
        _texture = new Texture2D(GraphicsDevice, 1, 1);
        _texture.SetData([Color.White]);

        _graphics.PreferredBackBufferWidth = (int)screenWidth;
        _graphics.PreferredBackBufferHeight = (int)screenHeight;
        this.Window.AllowUserResizing = false;

        for (int i = 0; i < 9; i++)
        {
            int x = (i % 3 * 150) + 50;
            int y = (i / 3 * 150) + (this.Window.ClientBounds.Height - 400) / 2;

            shapes.makeNewShape(i, 100, Color.GhostWhite, _texture, false, true, x, y);
            numShapes++;
        }

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        textureHandler.Add(0, Content.Load<Texture2D>("Cross"));
        textureHandler.Add(1, Content.Load<Texture2D>("Nought"));
        textureHandler.Add(2, Content.Load<Texture2D>("CrossFancy"));
        textureHandler.Add(3, Content.Load<Texture2D>("NoughtFancy"));
        textureHandler.Add(4, Content.Load<Texture2D>("GameBackground"));
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        mouse = Mouse.GetState();

        for (int i = 0; i < numShapes; i++)
        {
            Shape usingShape = shapes.shapes[i];

            if (detectForMouseIntersection(usingShape) && usingShape.clickable)
            {
                if (mouse.LeftButton == ButtonState.Pressed)
                {
                    clickedButton = i;
                }
                usingShape.color = Color.Blue;
            }

            int row = 10, col = 10;

            if (clickedButton != -1)
            {
                row = clickedButton / 3;
                col = clickedButton % 3;

                if (!playerTurn) clickedButton = -1;
            }

            if (playerTurn && clickedButton != -1)
            {
                boardSample = gamePlayer.DoGameTick(true, col, row);
                playerTurn = false;
            }
            else if (!playerTurn)
            {
                boardSample = gamePlayer.DoGameTick(false, 10, 10);
                playerTurn = true;
            }

            boardDisplay(boardSample);
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.LightPink);

        _spriteBatch.Begin();

        drawBackgrounds();

        for (int i = 0; i < numShapes; i++)
        {
            Shape usingShape = shapes.shapes[i];
            _spriteBatch.Draw(_texture,
                        new Rectangle(usingShape.currentShape.X - 3,
                                    usingShape.currentShape.Y - 3,
                                    usingShape.currentShape.Height + 6,
                                    usingShape.currentShape.Width + 6),
                        Color.SaddleBrown);
            _spriteBatch.Draw(usingShape.texture, usingShape.currentShape, usingShape.color);
        }


        _spriteBatch.End();

        base.Draw(gameTime);
    }

    public bool detectForMouseIntersection(Shape shape)
    {
        Vector2 MousePos = new Vector2(mouse.Position.X, mouse.Position.Y);

        if (MousePos.X > shape.position.X
            && MousePos.X < shape.position.X + shape.size
            && MousePos.Y > shape.position.Y
            && MousePos.Y < shape.position.Y + shape.size)
        {
            return true;
        }

        return false;
    }

    public void boardDisplay(GamePiece[,] boardSample)
    {

        for (int x = 0; x < 3; x++)
        {
            for (int y = 0; y < 3; y++)
            {
                if (boardSample[x, y] == null)
                {
                    shapes.shapes[(3 * y) + x].color = Color.SaddleBrown;
                }
                else if (boardSample[x, y].getType() == true)
                {
                    shapes.shapes[(3 * y) + x].texture = textureHandler[2];
                    shapes.shapes[(3 * y) + x].color = Color.White;
                    shapes.shapes[(3 * y) + x].clickable = false;
                }
                else if (boardSample[x, y].getType() == false)
                {
                    shapes.shapes[(3 * y) + x].texture = textureHandler[3];
                    shapes.shapes[(3 * y) + x].color = Color.White;
                    shapes.shapes[(3 * y) + x].clickable = false;
                }
            }
        }
    }

    public void drawBackgrounds()
    {
        Texture2D backDrop = Content.Load<Texture2D>("BackGroundBeachImage");
        _spriteBatch.Draw(backDrop, new Rectangle(0, 0, (int)screenWidth, (int)screenHeight), Color.White);
        _spriteBatch.Draw(textureHandler[4], screenManager.gameBox, Color.White);

    }
}
