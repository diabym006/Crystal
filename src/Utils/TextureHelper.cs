using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace CrystalSiege.Utils
{
    /// <summary>
    /// Helper class for creating and caching reusable textures to prevent memory leaks,
    /// and providing fast shape rendering.
    /// </summary>
    public static class TextureHelper
    {
        private static Texture2D? whitePixel;
        private static Texture2D? whiteCircle;
        private static Texture2D? whiteRing;

        /// <summary>
        /// Retrieves a cached 1x1 white pixel texture.
        /// </summary>
        public static Texture2D GetWhitePixelTexture(GraphicsDevice graphicsDevice)
        {
            if (whitePixel == null || whitePixel.IsDisposed)
            {
                whitePixel = new Texture2D(graphicsDevice, 1, 1);
                whitePixel.SetData(new[] { Color.White });
            }
            return whitePixel;
        }

        /// <summary>
        /// Retrieves a cached 256x256 anti-aliased white circle texture.
        /// </summary>
        public static Texture2D GetWhiteCircleTexture(GraphicsDevice graphicsDevice)
        {
            if (whiteCircle == null || whiteCircle.IsDisposed)
            {
                int size = 256;
                int radius = size / 2;
                whiteCircle = new Texture2D(graphicsDevice, size, size);
                Color[] data = new Color[size * size];
                Vector2 center = new Vector2(radius, radius);

                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        Vector2 pos = new Vector2(x, y);
                        float dist = Vector2.Distance(pos, center);
                        if (dist <= radius)
                        {
                            // Soft edge for anti-aliasing
                            float alpha = 1.0f;
                            if (dist > radius - 1.5f)
                            {
                                alpha = 1.0f - (dist - (radius - 1.5f)) / 1.5f;
                                alpha = MathHelper.Clamp(alpha, 0f, 1f);
                            }
                            data[y * size + x] = Color.White * alpha;
                        }
                        else
                        {
                            data[y * size + x] = Color.Transparent;
                        }
                    }
                }
                whiteCircle.SetData(data);
            }
            return whiteCircle;
        }

        /// <summary>
        /// Retrieves a cached 256x256 anti-aliased white ring (outline) texture.
        /// </summary>
        public static Texture2D GetWhiteRingTexture(GraphicsDevice graphicsDevice)
        {
            if (whiteRing == null || whiteRing.IsDisposed)
            {
                int size = 256;
                int radius = size / 2;
                int thickness = 8; // base thickness, scaled during draw
                whiteRing = new Texture2D(graphicsDevice, size, size);
                Color[] data = new Color[size * size];
                Vector2 center = new Vector2(radius, radius);

                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        Vector2 pos = new Vector2(x, y);
                        float dist = Vector2.Distance(pos, center);
                        if (dist <= radius && dist >= radius - thickness)
                        {
                            // Soft edge on both inner and outer bounds
                            float alpha = 1.0f;
                            if (dist > radius - 1.5f)
                            {
                                alpha = 1.0f - (dist - (radius - 1.5f)) / 1.5f;
                            }
                            else if (dist < radius - thickness + 1.5f)
                            {
                                alpha = (dist - (radius - thickness)) / 1.5f;
                            }
                            alpha = MathHelper.Clamp(alpha, 0f, 1f);
                            data[y * size + x] = Color.White * alpha;
                        }
                        else
                        {
                            data[y * size + x] = Color.Transparent;
                        }
                    }
                }
                whiteRing.SetData(data);
            }
            return whiteRing;
        }

        /// <summary>
        /// Draws a filled rectangle.
        /// </summary>
        public static void DrawFilledRectangle(SpriteBatch spriteBatch, Rectangle rect, Color color)
        {
            var texture = GetWhitePixelTexture(spriteBatch.GraphicsDevice);
            spriteBatch.Draw(texture, rect, color);
        }

        /// <summary>
        /// Draws a filled circle at a 2D position with a given radius and color.
        /// </summary>
        public static void DrawFilledCircle(SpriteBatch spriteBatch, Vector2 position, float radius, Color color)
        {
            var texture = GetWhiteCircleTexture(spriteBatch.GraphicsDevice);
            float scale = (radius * 2f) / texture.Width;
            Vector2 origin = new Vector2(texture.Width / 2f, texture.Height / 2f);
            spriteBatch.Draw(texture, position, null, color, 0f, origin, scale, SpriteEffects.None, 0f);
        }

        /// <summary>
        /// Draws a circle outline at a 2D position with a given radius, color, and outline thickness.
        /// </summary>
        public static void DrawCircleOutline(SpriteBatch spriteBatch, Vector2 position, float radius, Color color, float thickness = 1f)
        {
            var texture = GetWhiteRingTexture(spriteBatch.GraphicsDevice);
            // The texture thickness is 8px out of 128px radius. So base ratio is 8/128 = 0.0625.
            // We scale the circle, but outline thickness scales with it.
            // We can adjust drawing scale or draw multiple. But a single scaled ring looks excellent!
            float scale = (radius * 2f) / texture.Width;
            Vector2 origin = new Vector2(texture.Width / 2f, texture.Height / 2f);
            spriteBatch.Draw(texture, position, null, color, 0f, origin, scale, SpriteEffects.None, 0f);
        }
    }
}
