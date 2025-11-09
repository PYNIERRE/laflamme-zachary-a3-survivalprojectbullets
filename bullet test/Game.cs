// Include the namespaces (code libraries) you need below.
using System;
using System.Numerics;
using static System.Runtime.InteropServices.JavaScript.JSType;

// The namespace your code is in.
namespace MohawkGame2D
{
    /// <summary>
    ///     Your game code goes inside this class!
    /// </summary>
    public class Game
    {
        // Place your variables here:
        Bullet[] bullets = new Bullet[100];
        int bulletIndex = 0;
        Vector2 centerScreen = Window.Size / 2.0f;

        /// <summary>
        ///     Setup runs once before the game loop begins.
        /// </summary>
        public void Setup()
        {
            Window.SetTitle("Bullet Spawning");
            Window.SetSize(800, 600);
        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            Window.ClearBackground(Color.White);

            ProcessInputs();
            if (gameRunning)
            {
                ProcessPlayerGravity();
                ProcessPlayerCollisions();
            }

            if (Input.IsMouseButtonPressed(MouseInput.Left)) SpawnBullet(); //test

            // call update on all bullets
            for (int i = 0; i < bullets.Length; i++)
            {
                // skip the bullet in the array if it hasnt been spawned yet
                if (bullets[i] == null) continue;

                bullets[i].Update();
            }
            

        }
        void ProcessPlayerGravity()
        {
            plrVelocity += gravity * Time.DeltaTime; // velocity changes because of gravity, position changes because of velocity
            plrPosition += plrVelocity * Time.DeltaTime;
        }
        void ProcessInputs()
        {
            if (Input.IsKeyboardKeyPressed(KeyboardInput.Space))
            {
                // when reset button is pressed, move rectangle back to initial position
                plrPosition = new Vector2(centerScreen);
                plrVelocity = new Vector2(0, 0);
                gameRunning = false;
            }
            if (Input.IsKeyboardKeyPressed(KeyboardInput.Enter))
            {
                gameRunning = true;
                plrVelocity = 500.0f * Random.Vector2();
            }

            if (Input.IsKeyboardKeyPressed(KeyboardInput.W))
        }
        void ProcessCollisions()
        {
            float topEdge = plrPosition.Y;
            float bottomEdge = plrPosition.Y + plrSize.Y;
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
            void SpawnBullet()
        {
            // if this bullet slot is already occupied, don't fire a new bullet / only spawn a new bullet if the current slot is unoccupied
            if (bullets[bulletIndex] != null) return;

            // when mouse button is pressed, spawn a bullet!
            Bullet bullet = new Bullet();

            bullet.position = centerScreen;
            
            Vector2 centerToMouse = Input.GetMousePosition() - centerScreen;
            bullet.velocity = Vector2.Normalize(centerToMouse); // normalize takes the same distance and rotation as this vector, and makes the distance 1 px

            bullets[bulletIndex] = bullet;
            bulletIndex++;

            if (bulletIndex >= bullets.Length) bulletIndex = 0;
        }
    }

}
