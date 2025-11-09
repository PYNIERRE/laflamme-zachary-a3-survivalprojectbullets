// Include the namespaces (code libraries) you need below.
using System;
using System.Numerics;

// The namespace your code is in.
namespace MohawkGame2D
{
    /// <summary>
    ///     Your game code goes inside this class!
    /// </summary>
    public class Game
    {
        // Place your variables here:
        Vector2 rectPosition = new Vector2(400 - 20, 100);
        Vector2 rectSize = new Vector2(40, 60);
        Vector2 rectVelocity = new Vector2(0, 0);

        Vector2 gravity = new Vector2(0, 500);

        float friction = 1.0f;

        bool gameRunning = false;
        /// <summary>
        ///     Setup runs once before the game loop begins.
        /// </summary>
        public void Setup()
        {
            Window.SetSize(800, 600);
            Window.SetTitle("Basic Collision Demo");
        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            Window.ClearBackground(new Color("#F0F0F0"));
            DrawMajorGridLines();
            DrawMinorGridLines();

            Text.Draw("Reset: Spacebar", 10, 10);
            Text.Draw("Start: Enter", 10, 50);

            ProcessInputs();
            if (gameRunning)
            {
                ProcessGravity();
                ProcessCollisions();
            }



            DrawRectangles();
        }
        
        void ProcessInputs()
        {
            if (Input.IsKeyboardKeyPressed(KeyboardInput.Space))
            {
                // when reset button is pressed, move rectangle back to initial position
                rectPosition = new Vector2(300, 100);
                rectVelocity = new Vector2(0, 0);
                gameRunning = false;
            }
            if (Input.IsKeyboardKeyPressed(KeyboardInput.Enter))
            {
                gameRunning = true;
                rectVelocity = 500.0f * Random.Vector2();
            }
        }

        void ProcessCollisions()
        {
            float topEdge = rectPosition.Y;
            float bottomEdge = rectPosition.Y + rectSize.Y;
            float leftEdge = rectPosition.X;
            float rightEdge = rectPosition.X + rectSize.X;

            // got speedran, finish later and look over the course recording. bottomEdge is correct

            if (topEdge < 0)
            {
                rectVelocity.Y *= -1 * friction;
                rectPosition.Y = 0;
            }

            if (bottomEdge > Window.Height)
            {
                rectVelocity.Y *= -1 * friction;
                rectPosition.Y = Window.Height - rectSize.Y;
            }

            if (leftEdge < 0)
            {
                rectVelocity.X *= -1 * friction;
                rectPosition.X = 0;
            }

            if (rightEdge > Window.Width)
            {
                rectVelocity.X *= -1 * friction;
                rectPosition.X = Window.Width - rectSize.X;
            }
        }
        void ProcessGravity()
        {
            rectVelocity += gravity * Time.DeltaTime; // velocity changes because of gravity, position changes because of velocity
            rectPosition += rectVelocity * Time.DeltaTime;
        }

        void DrawMajorGridLines()
        {
            Draw.LineSize = 2;
            Draw.LineColor = Color.LightGray;

            // draw vertical gridlines
            for (int x = 0; x < Window.Width; x += 100)
            {
                Draw.Line(x, 0, x, Window.Height);
            }

            // draw horizontal gridlines
            for (int y = 0; y < Window.Height; y += 100)
            {
                Draw.Line(0, y, Window.Width, y);
            }
        }

        void DrawMinorGridLines()
        {
            Draw.LineSize = 1;
            Draw.LineColor = Color.LightGray;

            // draw vertical gridlines
            for (int x = 0; x < Window.Width; x += 20)
            {
                Draw.Line(x, 0, x, Window.Height);
            }

            // draw horizontal gridlines
            for (int y = 0; y < Window.Height; y += 20)
            {
                Draw.Line(0, y, Window.Width, y);
            }
        }

        void DrawRectangles()
        {
            Draw.LineSize = 2;
            Draw.LineColor = Color.Black;
            Draw.FillColor = Color.White;
            Draw.Rectangle(rectPosition, rectSize);
        }
    }
}
