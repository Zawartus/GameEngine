using System;
using SFML.Graphics;
using SFML.System;
using SFML.Window;

namespace GameEngine.Source
{
    internal class Engine
    {
        public uint height = 500;
        public uint width = 500;

        public string title = "Game Engine 0.0.1";
        public Color windowColor = Color.Black;

        public static RenderWindow app = null!;

        public Engine(uint WIDTH, uint HEIGHT, string TITLE, Color WINDOWCOLOR)
        {
            width = WIDTH;
            height = HEIGHT;
            title = TITLE;
            windowColor = WINDOWCOLOR;

            app = new RenderWindow(
                new VideoMode(new Vector2u(width, height)),
                title,
                Styles.Resize | Styles.Close,
                State.Windowed
            );

            app.KeyPressed += App_KeyPressed;
            app.KeyReleased += App_KeyReleased;
            app.Closed += App_Closed;
            app.Resized += App_Resized;

            app.SetFramerateLimit(144);
        }

        public void Run()
        {
            while (app.IsOpen)
            {
                app.DispatchEvents();

                if (!app.IsOpen)
                {
                    break;
                }

                app.Clear(windowColor);
                app.Display();
            }

            app.Dispose();
        }

        private void App_Closed(object? sender, EventArgs e)
        {
            app.Close();
        }

        private void App_Resized(object? sender, SizeEventArgs e)
        {
            width = app.Size.X;
            height = app.Size.Y;
        }

        private void App_KeyPressed(object? sender, KeyEventArgs e)
        {
            if (e.Code == Keyboard.Key.Escape)
            {
                app.Close();
            }
        }

        private void App_KeyReleased(object? sender, KeyEventArgs e)
        {
            // Obsługa puszczenia klawisza.
        }
    }
}