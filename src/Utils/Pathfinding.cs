using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace CrystalSiege.Utils
{
    /// <summary>
    /// Helper functions for pathfinding and level design.
    /// </summary>
    public static class Pathfinding
    {
        /// <summary>
        /// Creates a simple path for enemies to follow.
        /// </summary>
        public static List<Vector2> CreateSimplePath(Vector2 start, Vector2 end, int waypoints = 5)
        {
            List<Vector2> path = new List<Vector2> { start };

            // Create intermediate waypoints
            for (int i = 1; i < waypoints; i++)
            {
                float t = i / (float)waypoints;
                Vector2 lerped = Vector2.Lerp(start, end, t);
                
                // Add some variation
                if (i % 2 == 0)
                {
                    lerped += new Vector2(100, 0);
                }
                else
                {
                    lerped += new Vector2(-100, 0);
                }

                path.Add(lerped);
            }

            path.Add(end);
            return path;
        }

        /// <summary>
        /// Creates a winding path for the enemies.
        /// </summary>
        public static List<Vector2> CreateWindingPath(int screenWidth, int screenHeight)
        {
            List<Vector2> path = new List<Vector2>
            {
                new Vector2(50, screenHeight / 2),
                new Vector2(150, screenHeight / 4),
                new Vector2(300, screenHeight / 2),
                new Vector2(450, screenHeight * 3 / 4),
                new Vector2(600, screenHeight / 3),
                new Vector2(750, screenHeight * 2 / 3),
                new Vector2(screenWidth - 50, screenHeight / 2)
            };

            return path;
        }

        /// <summary>
        /// Finds the closest point on a path to a given position.
        /// </summary>
        public static Vector2 GetClosestPointOnPath(Vector2 position, List<Vector2> path)
        {
            float minDistance = float.MaxValue;
            Vector2 closest = path[0];

            foreach (Vector2 point in path)
            {
                float distance = Vector2.Distance(position, point);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    closest = point;
                }
            }

            return closest;
        }
    }
}
