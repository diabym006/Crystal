using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace CrystalSiege.Utils
{
    /// <summary>
    /// Utility class for generating and rendering procedural 3D shapes.
    /// Uses cached unit meshes to render low-poly geometry with high performance.
    /// </summary>
    public static class Geometry3D
    {
        // Unit meshes
        private static VertexPositionColorNormal[]? cubeVertices;
        private static short[]? cubeIndices;

        private static VertexPositionColorNormal[]? cylinderVertices;
        private static short[]? cylinderIndices;

        private static VertexPositionColorNormal[]? coneVertices;
        private static short[]? coneIndices;

        private static VertexPositionColorNormal[]? sphereVertices;
        private static short[]? sphereIndices;

        private static VertexPositionColorNormal[]? octahedronVertices;
        private static short[]? octahedronIndices;

        /// <summary>
        /// Initializes all procedural meshes if they are not already created.
        /// </summary>
        public static void Initialize(GraphicsDevice graphicsDevice)
        {
            if (cubeVertices == null) CreateCube();
            if (cylinderVertices == null) CreateCylinder(16);
            if (coneVertices == null) CreateCone(16);
            if (sphereVertices == null) CreateSphere(12, 12);
            if (octahedronVertices == null) CreateOctahedron();
        }

        #region Mesh Generation

        private static void CreateCube()
        {
            cubeVertices = new VertexPositionColorNormal[24];
            cubeIndices = new short[36];

            Vector3[] normals = new Vector3[]
            {
                new Vector3(0, 0, 1),  // Front
                new Vector3(0, 0, -1), // Back
                new Vector3(1, 0, 0),  // Right
                new Vector3(-1, 0, 0), // Left
                new Vector3(0, 1, 0),  // Top
                new Vector3(0, -1, 0)  // Bottom
            };

            int vIndex = 0;
            int iIndex = 0;

            for (int face = 0; face < 6; face++)
            {
                Vector3 normal = normals[face];
                Vector3 side1 = new Vector3(normal.Y, normal.Z, normal.X);
                Vector3 side2 = Vector3.Cross(normal, side1);

                // Four corners of the face
                Vector3 p0 = (normal - side1 - side2) * 0.5f;
                Vector3 p1 = (normal - side1 + side2) * 0.5f;
                Vector3 p2 = (normal + side1 + side2) * 0.5f;
                Vector3 p3 = (normal + side1 - side2) * 0.5f;

                cubeVertices[vIndex + 0] = new VertexPositionColorNormal(p0, Color.White, normal);
                cubeVertices[vIndex + 1] = new VertexPositionColorNormal(p1, Color.White, normal);
                cubeVertices[vIndex + 2] = new VertexPositionColorNormal(p2, Color.White, normal);
                cubeVertices[vIndex + 3] = new VertexPositionColorNormal(p3, Color.White, normal);

                cubeIndices[iIndex + 0] = (short)(vIndex + 0);
                cubeIndices[iIndex + 1] = (short)(vIndex + 1);
                cubeIndices[iIndex + 2] = (short)(vIndex + 2);
                cubeIndices[iIndex + 3] = (short)(vIndex + 0);
                cubeIndices[iIndex + 4] = (short)(vIndex + 2);
                cubeIndices[iIndex + 5] = (short)(vIndex + 3);

                vIndex += 4;
                iIndex += 6;
            }
        }

        private static void CreateCylinder(int segments)
        {
            // A cylinder from Y=0 to Y=1, radius 0.5
            int vertexCount = (segments + 1) * 2 + (segments + 1) * 2; // Side vertices + Top Cap + Bottom Cap
            cylinderVertices = new VertexPositionColorNormal[vertexCount];
            
            int indexCount = segments * 6 + segments * 3 * 2; // Side faces + Top cap triangles + Bottom cap triangles
            cylinderIndices = new short[indexCount];

            int vIndex = 0;
            int iIndex = 0;

            // Sides
            for (int i = 0; i <= segments; i++)
            {
                float angle = (float)i / segments * MathHelper.TwoPi;
                float x = (float)Math.Cos(angle) * 0.5f;
                float z = (float)Math.Sin(angle) * 0.5f;
                Vector3 normal = new Vector3(x, 0, z);
                normal.Normalize();

                cylinderVertices[vIndex + 0] = new VertexPositionColorNormal(new Vector3(x, 0f, z), Color.White, normal);
                cylinderVertices[vIndex + 1] = new VertexPositionColorNormal(new Vector3(x, 1f, z), Color.White, normal);

                if (i < segments)
                {
                    int next = vIndex + 2;
                    cylinderIndices[iIndex + 0] = (short)(vIndex + 0);
                    cylinderIndices[iIndex + 1] = (short)(vIndex + 1);
                    cylinderIndices[iIndex + 2] = (short)(next + 1);

                    cylinderIndices[iIndex + 3] = (short)(vIndex + 0);
                    cylinderIndices[iIndex + 4] = (short)(next + 1);
                    cylinderIndices[iIndex + 5] = (short)(next + 0);
                    iIndex += 6;
                }
                vIndex += 2;
            }

            // Top Cap (Y=1)
            int topCapStart = vIndex;
            for (int i = 0; i <= segments; i++)
            {
                float angle = (float)i / segments * MathHelper.TwoPi;
                float x = (float)Math.Cos(angle) * 0.5f;
                float z = (float)Math.Sin(angle) * 0.5f;

                cylinderVertices[vIndex] = new VertexPositionColorNormal(new Vector3(x, 1f, z), Color.White, Vector3.Up);

                if (i > 1 && i <= segments)
                {
                    cylinderIndices[iIndex + 0] = (short)topCapStart;
                    cylinderIndices[iIndex + 1] = (short)(vIndex - 1);
                    cylinderIndices[iIndex + 2] = (short)vIndex;
                    iIndex += 3;
                }
                vIndex++;
            }

            // Bottom Cap (Y=0)
            int bottomCapStart = vIndex;
            for (int i = 0; i <= segments; i++)
            {
                float angle = (float)i / segments * MathHelper.TwoPi;
                float x = (float)Math.Cos(angle) * 0.5f;
                float z = (float)Math.Sin(angle) * 0.5f;

                cylinderVertices[vIndex] = new VertexPositionColorNormal(new Vector3(x, 0f, z), Color.White, Vector3.Down);

                if (i > 1 && i <= segments)
                {
                    cylinderIndices[iIndex + 0] = (short)bottomCapStart;
                    cylinderIndices[iIndex + 1] = (short)vIndex;
                    cylinderIndices[iIndex + 2] = (short)(vIndex - 1);
                    iIndex += 3;
                }
                vIndex++;
            }
        }

        private static void CreateCone(int segments)
        {
            // A cone from Y=0 to Y=1, radius 0.5
            int vertexCount = (segments + 1) * 2 + (segments + 1); // Side vertices + Bottom cap
            coneVertices = new VertexPositionColorNormal[vertexCount];

            int indexCount = segments * 3 + segments * 3; // Sides + Bottom cap
            coneIndices = new short[indexCount];

            int vIndex = 0;
            int iIndex = 0;

            // Sides (Y=0 to Y=1 at apex)
            for (int i = 0; i <= segments; i++)
            {
                float angle = (float)i / segments * MathHelper.TwoPi;
                float x = (float)Math.Cos(angle) * 0.5f;
                float z = (float)Math.Sin(angle) * 0.5f;

                // Normal on a cone side slopes up slightly
                Vector3 normal = new Vector3(x, 0.5f, z);
                normal.Normalize();

                coneVertices[vIndex + 0] = new VertexPositionColorNormal(new Vector3(x, 0f, z), Color.White, normal);
                coneVertices[vIndex + 1] = new VertexPositionColorNormal(new Vector3(0f, 1f, 0f), Color.White, normal);

                if (i < segments)
                {
                    int next = vIndex + 2;
                    coneIndices[iIndex + 0] = (short)(vIndex + 0);
                    coneIndices[iIndex + 1] = (short)(vIndex + 1);
                    coneIndices[iIndex + 2] = (short)(next + 0);
                    iIndex += 3;
                }
                vIndex += 2;
            }

            // Bottom Cap (Y=0)
            int bottomCapStart = vIndex;
            for (int i = 0; i <= segments; i++)
            {
                float angle = (float)i / segments * MathHelper.TwoPi;
                float x = (float)Math.Cos(angle) * 0.5f;
                float z = (float)Math.Sin(angle) * 0.5f;

                coneVertices[vIndex] = new VertexPositionColorNormal(new Vector3(x, 0f, z), Color.White, Vector3.Down);

                if (i > 1 && i <= segments)
                {
                    coneIndices[iIndex + 0] = (short)bottomCapStart;
                    coneIndices[iIndex + 1] = (short)vIndex;
                    coneIndices[iIndex + 2] = (short)(vIndex - 1);
                    iIndex += 3;
                }
                vIndex++;
            }
        }

        private static void CreateSphere(int slices, int stacks)
        {
            // A sphere centered at (0,0,0), radius 0.5
            int vertexCount = (slices + 1) * (stacks + 1);
            sphereVertices = new VertexPositionColorNormal[vertexCount];

            int indexCount = slices * stacks * 6;
            sphereIndices = new short[indexCount];

            int vIndex = 0;
            int iIndex = 0;

            for (int stack = 0; stack <= stacks; stack++)
            {
                float phi = (float)stack / stacks * MathHelper.Pi;
                float y = (float)Math.Cos(phi) * 0.5f;
                float r = (float)Math.Sin(phi) * 0.5f;

                for (int slice = 0; slice <= slices; slice++)
                {
                    float theta = (float)slice / slices * MathHelper.TwoPi;
                    float x = (float)Math.Cos(theta) * r;
                    float z = (float)Math.Sin(theta) * r;

                    Vector3 pos = new Vector3(x, y, z);
                    Vector3 normal = Vector3.Normalize(pos);

                    sphereVertices[vIndex] = new VertexPositionColorNormal(pos, Color.White, normal);

                    if (stack < stacks && slice < slices)
                    {
                        int nextRow = vIndex + slices + 1;
                        sphereIndices[iIndex + 0] = (short)vIndex;
                        sphereIndices[iIndex + 1] = (short)(vIndex + 1);
                        sphereIndices[iIndex + 2] = (short)(nextRow + 1);

                        sphereIndices[iIndex + 3] = (short)vIndex;
                        sphereIndices[iIndex + 4] = (short)(nextRow + 1);
                        sphereIndices[iIndex + 5] = (short)nextRow;
                        iIndex += 6;
                    }
                    vIndex++;
                }
            }
        }

        private static void CreateOctahedron()
        {
            // A double pyramid from Y = -0.5 to Y = 0.5, centered, size 0.5
            octahedronVertices = new VertexPositionColorNormal[6];
            octahedronIndices = new short[24];

            // 6 vertices
            octahedronVertices[0] = new VertexPositionColorNormal(new Vector3(0, 0.5f, 0), Color.White, Vector3.Up); // Top
            octahedronVertices[1] = new VertexPositionColorNormal(new Vector3(0, -0.5f, 0), Color.White, Vector3.Down); // Bottom
            
            // Middle ring
            octahedronVertices[2] = new VertexPositionColorNormal(new Vector3(0.5f, 0, 0), Color.White, Vector3.Right);
            octahedronVertices[3] = new VertexPositionColorNormal(new Vector3(0, 0, 0.5f), Color.White, Vector3.Forward);
            octahedronVertices[4] = new VertexPositionColorNormal(new Vector3(-0.5f, 0, 0), Color.White, Vector3.Left);
            octahedronVertices[5] = new VertexPositionColorNormal(new Vector3(0, 0, -0.5f), Color.White, Vector3.Backward);

            // 8 faces (triangles)
            short[] indices = new short[]
            {
                0, 3, 2,
                0, 4, 3,
                0, 5, 4,
                0, 2, 5,
                1, 2, 3,
                1, 3, 4,
                1, 4, 5,
                1, 5, 2
            };

            Array.Copy(indices, octahedronIndices, indices.Length);
        }

        #endregion

        #region Draw Methods

        public static void DrawCube(GraphicsDevice graphicsDevice, BasicEffect effect, Vector3 position, Vector3 scale, Color color, float rotationY = 0f)
        {
            Initialize(graphicsDevice);
            if (cubeVertices == null || cubeIndices == null) return;

            // Set color
            for (int i = 0; i < cubeVertices.Length; i++)
                cubeVertices[i].Color = color;

            effect.World = Matrix.CreateScale(scale) * 
                           Matrix.CreateRotationY(rotationY) *
                           Matrix.CreateTranslation(position);

            foreach (var pass in effect.CurrentTechnique.Passes)
            {
                pass.Apply();
                graphicsDevice.DrawUserIndexedPrimitives(
                    PrimitiveType.TriangleList,
                    cubeVertices, 0, cubeVertices.Length,
                    cubeIndices, 0, cubeIndices.Length / 3
                );
            }
        }

        public static void DrawCylinder(GraphicsDevice graphicsDevice, BasicEffect effect, Vector3 position, Vector3 scale, Color color, float rotationX = 0f, float rotationY = 0f)
        {
            Initialize(graphicsDevice);
            if (cylinderVertices == null || cylinderIndices == null) return;

            for (int i = 0; i < cylinderVertices.Length; i++)
                cylinderVertices[i].Color = color;

            effect.World = Matrix.CreateScale(scale) *
                           Matrix.CreateRotationX(rotationX) *
                           Matrix.CreateRotationY(rotationY) *
                           Matrix.CreateTranslation(position);

            foreach (var pass in effect.CurrentTechnique.Passes)
            {
                pass.Apply();
                graphicsDevice.DrawUserIndexedPrimitives(
                    PrimitiveType.TriangleList,
                    cylinderVertices, 0, cylinderVertices.Length,
                    cylinderIndices, 0, cylinderIndices.Length / 3
                );
            }
        }

        public static void DrawCone(GraphicsDevice graphicsDevice, BasicEffect effect, Vector3 position, Vector3 scale, Color color, float rotationY = 0f)
        {
            Initialize(graphicsDevice);
            if (coneVertices == null || coneIndices == null) return;

            for (int i = 0; i < coneVertices.Length; i++)
                coneVertices[i].Color = color;

            effect.World = Matrix.CreateScale(scale) *
                           Matrix.CreateRotationY(rotationY) *
                           Matrix.CreateTranslation(position);

            foreach (var pass in effect.CurrentTechnique.Passes)
            {
                pass.Apply();
                graphicsDevice.DrawUserIndexedPrimitives(
                    PrimitiveType.TriangleList,
                    coneVertices, 0, coneVertices.Length,
                    coneIndices, 0, coneIndices.Length / 3
                );
            }
        }

        public static void DrawSphere(GraphicsDevice graphicsDevice, BasicEffect effect, Vector3 position, float radius, Color color)
        {
            Initialize(graphicsDevice);
            if (sphereVertices == null || sphereIndices == null) return;

            for (int i = 0; i < sphereVertices.Length; i++)
                sphereVertices[i].Color = color;

            effect.World = Matrix.CreateScale(radius * 2f) * Matrix.CreateTranslation(position);

            foreach (var pass in effect.CurrentTechnique.Passes)
            {
                pass.Apply();
                graphicsDevice.DrawUserIndexedPrimitives(
                    PrimitiveType.TriangleList,
                    sphereVertices, 0, sphereVertices.Length,
                    sphereIndices, 0, sphereIndices.Length / 3
                );
            }
        }

        public static void DrawOctahedron(GraphicsDevice graphicsDevice, BasicEffect effect, Vector3 position, Vector3 scale, Color color, float rotationY = 0f)
        {
            Initialize(graphicsDevice);
            if (octahedronVertices == null || octahedronIndices == null) return;

            for (int i = 0; i < octahedronVertices.Length; i++)
                octahedronVertices[i].Color = color;

            effect.World = Matrix.CreateScale(scale) *
                           Matrix.CreateRotationY(rotationY) *
                           Matrix.CreateTranslation(position);

            foreach (var pass in effect.CurrentTechnique.Passes)
            {
                pass.Apply();
                graphicsDevice.DrawUserIndexedPrimitives(
                    PrimitiveType.TriangleList,
                    octahedronVertices, 0, octahedronVertices.Length,
                    octahedronIndices, 0, octahedronIndices.Length / 3
                );
            }
        }

        #endregion
    }

    /// <summary>
    /// Custom vertex format containing position, color, and normal for 3D lighting.
    /// </summary>
    public struct VertexPositionColorNormal : IVertexType
    {
        public Vector3 Position;
        public Color Color;
        public Vector3 Normal;

        public static readonly VertexDeclaration VertexDeclaration = new VertexDeclaration
        (
            new VertexElement(0, VertexElementFormat.Vector3, VertexElementUsage.Position, 0),
            new VertexElement(12, VertexElementFormat.Color, VertexElementUsage.Color, 0),
            new VertexElement(16, VertexElementFormat.Vector3, VertexElementUsage.Normal, 0)
        );

        public VertexPositionColorNormal(Vector3 position, Color color, Vector3 normal)
        {
            Position = position;
            Color = color;
            Normal = normal;
        }

        VertexDeclaration IVertexType.VertexDeclaration => VertexDeclaration;
    }
}
