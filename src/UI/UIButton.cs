using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using CrystalSiege.Utils;
using System;

namespace CrystalSiege.UI
{
    /// <summary>
    /// Interactive button component with hover states, glassmorphism styling, and events.
    /// </summary>
    public class UIButton
    {
        public Rectangle Bounds { get; set; }
        public string Text { get; set; }
        public Color BaseColor { get; set; }
        public Color HoverColor { get; set; }
        public Color ClickColor { get; set; }
        public Color TextColor { get; set; }
        public bool IsEnabled { get; set; }

        public event Action? OnClick;

        private bool isPressed = false;
        private float hoverLerp = 0f; // For smooth transition animations

        public UIButton(Rectangle bounds, string text)
        {
            Bounds = bounds;
            Text = text;
            BaseColor = Color.White * 0.1f;
            HoverColor = Color.White * 0.2f;
            ClickColor = Color.White * 0.35f;
            TextColor = Color.White;
            IsEnabled = true;
        }

        public void Update(MouseState mouseState, MouseState prevMouseState, GameTime gameTime)
        {
            if (!IsEnabled)
            {
                isPressed = false;
                hoverLerp = 0f;
                return;
            }

            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            Point mousePoint = mouseState.Position;

            if (Bounds.Contains(mousePoint))
            {
                hoverLerp = Math.Min(1f, hoverLerp + deltaTime * 8f); // Smooth fade in

                if (mouseState.LeftButton == ButtonState.Pressed)
                {
                    isPressed = true;
                }
                else
                {
                    // Click triggered on release
                    if (isPressed && prevMouseState.LeftButton == ButtonState.Pressed)
                    {
                        OnClick?.Invoke();
                    }
                    isPressed = false;
                }
            }
            else
            {
                isPressed = false;
                hoverLerp = Math.Max(0f, hoverLerp - deltaTime * 6f); // Smooth fade out
            }
        }

        public void Draw(SpriteBatch spriteBatch, SpriteFont font)
        {
            if (spriteBatch == null || font == null) return;

            // Compute background color based on hoverLerp and pressed state
            Color bg;
            Color borderColor;
            
            if (!IsEnabled)
            {
                bg = Color.Black * 0.3f;
                borderColor = Color.White * 0.05f;
            }
            else if (isPressed)
            {
                bg = ClickColor;
                borderColor = Color.White * 0.5f;
            }
            else
            {
                // Smooth interpolation between base and hover color
                bg = Color.Lerp(BaseColor, HoverColor, hoverLerp);
                borderColor = Color.Lerp(Color.White * 0.15f, Color.White * 0.45f, hoverLerp);
            }

            // 1. Draw glass background
            TextureHelper.DrawFilledRectangle(spriteBatch, Bounds, bg);

            // 2. Draw border (top, bottom, left, right)
            int t = 1; // thickness
            Rectangle top = new Rectangle(Bounds.X, Bounds.Y, Bounds.Width, t);
            Rectangle bottom = new Rectangle(Bounds.X, Bounds.Y + Bounds.Height - t, Bounds.Width, t);
            Rectangle left = new Rectangle(Bounds.X, Bounds.Y, t, Bounds.Height);
            Rectangle right = new Rectangle(Bounds.X + Bounds.Width - t, Bounds.Y, t, Bounds.Height);

            TextureHelper.DrawFilledRectangle(spriteBatch, top, borderColor);
            TextureHelper.DrawFilledRectangle(spriteBatch, bottom, borderColor);
            TextureHelper.DrawFilledRectangle(spriteBatch, left, borderColor);
            TextureHelper.DrawFilledRectangle(spriteBatch, right, borderColor);

            // 3. Draw text centered
            Vector2 textSize = font.MeasureString(Text);
            Vector2 textPos = new Vector2(
                Bounds.X + (Bounds.Width - textSize.X) / 2f,
                Bounds.Y + (Bounds.Height - textSize.Y) / 2f
            );

            Color finalTextColor = IsEnabled ? TextColor : Color.White * 0.3f;
            spriteBatch.DrawString(font, Text, textPos, finalTextColor);
        }
    }
}
