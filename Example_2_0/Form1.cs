using System;
using System.Windows.Forms;

using System.Drawing.Imaging;
using OpenTK;
using OpenTK.Graphics.OpenGL;
using System.Drawing;

namespace Example_2_0
{
    public partial class Form1 : Form
    {
        float AngleX = 0;
        float AngleY = 0;
        float AngleZ = 0;
        const float AngleDl = 2;
        int texID;
        bool textureLoaded = false;

        public Form1()
        {
            InitializeComponent();
        }

        int LoadTexture(string filePath)
        {
            try
            {
                // exists
                if (!System.IO.File.Exists(filePath))
                {
                    MessageBox.Show($"not found {filePath}", "Load texture error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return 0;
                }

                using (Bitmap bitmap = new Bitmap(filePath))
                {
                    int texID = GL.GenTexture();
                    GL.BindTexture(TextureTarget.Texture2D, texID);

                    BitmapData data = bitmap.LockBits(
                        new Rectangle(0, 0, bitmap.Width, bitmap.Height),
                        ImageLockMode.ReadOnly,
                        System.Drawing.Imaging.PixelFormat.Format32bppArgb
                        );
                    GL.TexImage2D(
                        TextureTarget.Texture2D, 
                        0,
                        PixelInternalFormat.Rgba,
                        data.Height,
                        data.Width,
                        0,
                        OpenTK.Graphics.OpenGL.PixelFormat.Bgra,
                        PixelType.UnsignedByte,
                        data.Scan0
                        );

                    bitmap.UnlockBits(data);

                    GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear);
                    GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);
                    GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.Repeat);
                    GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)TextureWrapMode.Repeat);

                    GL.GenerateMipmap(GenerateMipmapTarget.Texture2D);

                    return texID;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Load textrure error {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        private void SetupLights()
        {
            GL.Enable(EnableCap.Lighting);
            GL.Enable(EnableCap.Light0);
            GL.Enable(EnableCap.Normalize);

            float[] light0Pos = { 5.0f, 4.8f, -5.0f, 1.0f };
            float[] light0Ambient = { 0.2f, 0.2f, 0.2f, 1.0f };
            float[] light0Diffuse = { 0.8f, 0.8f, 0.8f, 1.0f };
            float[] light0Specular = { 1.0f, 1.0f, 1.0f, 1.0f };

            GL.Light(LightName.Light0, LightParameter.Position, light0Pos);
            GL.Light(LightName.Light0, LightParameter.Ambient, light0Ambient);
            GL.Light(LightName.Light0, LightParameter.Diffuse, light0Diffuse);
            GL.Light(LightName.Light0, LightParameter.Specular, light0Specular);
        }

        private void SetupProjection()
        {
            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadIdentity();

            float aspect = (float)glControl1.Width / (float)glControl1.Height;

            // Простая перспектива
            Matrix4 perspective = Matrix4.CreatePerspectiveFieldOfView(
                MathHelper.DegreesToRadians(45.0f),
                aspect,
                0.1f,
                100.0f);
            GL.LoadMatrix(ref perspective);

            GL.MatrixMode(MatrixMode.Modelview);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            glControl1.Width = this.Width - 50;
            glControl1.Height = this.Height - 50;

            texID = LoadTexture("Laba2TVR_1.jpg");
            textureLoaded = (texID != 0);

            SetupLights();
            SetupProjection();

            GL.Enable(EnableCap.DepthTest);
        }

        private void DrawSomething()
        {
            // Установка яркого материала
            float[] matAmbient = { 0.7f, 0.7f, 0.7f, 1.0f };
            float[] matDiffuse = { 0.9f, 0.9f, 0.9f, 1.0f };
            float[] matSpecular = { 1.0f, 1.0f, 1.0f, 1.0f };
            float matShininess = 64.0f;

            GL.Material(MaterialFace.Front, MaterialParameter.Ambient, matAmbient);
            GL.Material(MaterialFace.Front, MaterialParameter.Diffuse, matDiffuse);
            GL.Material(MaterialFace.Front, MaterialParameter.Specular, matSpecular);
            GL.Material(MaterialFace.Front, MaterialParameter.Shininess, matShininess);

            // Включаем текстуру если она есть
            if (textureLoaded)
            {
                GL.Enable(EnableCap.Texture2D);
                GL.BindTexture(TextureTarget.Texture2D, texID);
            }
            else
            {
                // Если текстуры нет, используем цвет
                GL.Color3(1.0f, 0.5f, 0.2f);
            }

            GL.Begin(PrimitiveType.Quads);

            // Передняя грань (Z = 1)
            GL.Normal3(0f, 0f, 1f);
            GL.TexCoord2(0, 1); GL.Vertex3(-1.0f, -1.0f, 1.0f);
            GL.TexCoord2(1, 1); GL.Vertex3(1.0f, -1.0f, 1.0f);
            GL.TexCoord2(1, 0); GL.Vertex3(1.0f, 1.0f, 1.0f);
            GL.TexCoord2(0, 0); GL.Vertex3(-1.0f, 1.0f, 1.0f);

            // Задняя грань (Z = -1)
            GL.Normal3(0f, 0f, -1f);
            GL.TexCoord2(0, 1); GL.Vertex3(-1.0f, -1.0f, -1.0f);
            GL.TexCoord2(1, 1); GL.Vertex3(1.0f, -1.0f, -1.0f);
            GL.TexCoord2(1, 0); GL.Vertex3(1.0f, 1.0f, -1.0f);
            GL.TexCoord2(0, 0); GL.Vertex3(-1.0f, 1.0f, -1.0f);

            // Верхняя грань (Y = 1)
            GL.Normal3(0f, 1f, 0f);
            GL.TexCoord2(0, 1); GL.Vertex3(-1.0f, 1.0f, -1.0f);
            GL.TexCoord2(1, 1); GL.Vertex3(1.0f, 1.0f, -1.0f);
            GL.TexCoord2(1, 0); GL.Vertex3(1.0f, 1.0f, 1.0f);
            GL.TexCoord2(0, 0); GL.Vertex3(-1.0f, 1.0f, 1.0f);

            // Нижняя грань (Y = -1)
            GL.Normal3(0f, -1f, 0f);
            GL.TexCoord2(0, 1); GL.Vertex3(-1.0f, -1.0f, -1.0f);
            GL.TexCoord2(1, 1); GL.Vertex3(1.0f, -1.0f, -1.0f);
            GL.TexCoord2(1, 0); GL.Vertex3(1.0f, -1.0f, 1.0f);
            GL.TexCoord2(0, 0); GL.Vertex3(-1.0f, -1.0f, 1.0f);

            // Правая грань (X = 1)
            GL.Normal3(1f, 0f, 0f);
            GL.TexCoord2(0, 1); GL.Vertex3(1.0f, -1.0f, -1.0f);
            GL.TexCoord2(1, 1); GL.Vertex3(1.0f, -1.0f, 1.0f);
            GL.TexCoord2(1, 0); GL.Vertex3(1.0f, 1.0f, 1.0f);
            GL.TexCoord2(0, 0); GL.Vertex3(1.0f, 1.0f, -1.0f);

            // Левая грань (X = -1)
            GL.Normal3(-1f, 0f, 0f);
            GL.TexCoord2(0, 1); GL.Vertex3(-1.0f, -1.0f, -1.0f);
            GL.TexCoord2(1, 1); GL.Vertex3(-1.0f, -1.0f, 1.0f);
            GL.TexCoord2(1, 0); GL.Vertex3(-1.0f, 1.0f, 1.0f);
            GL.TexCoord2(0, 0); GL.Vertex3(-1.0f, 1.0f, -1.0f);

            GL.End();

            if (textureLoaded)
                GL.Disable(EnableCap.Texture2D);
        }

        private void glControl1_Paint(object sender, PaintEventArgs e)
        {
            GL.ClearColor(0.75f, 0.5f, 0.5f, 1.0f);
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            GL.LoadIdentity();
            GL.Translate(0.0f, 0.0f, -10.0f);

            GL.Rotate(AngleX, 1.0, 0.0, 0.0);
            GL.Rotate(AngleY, 0.0, 1.0, 0.0);
            GL.Rotate(AngleZ, 0.0, 0.0, 1.0);

            GL.Enable(EnableCap.Lighting);
            GL.Enable(EnableCap.Light0);
            GL.Enable(EnableCap.Light1);

            //
            DrawSomething();

            GL.Disable(EnableCap.Lighting);

            GL.Flush();
            glControl1.SwapBuffers();
        }

        private void glControl1_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.W:
                    AngleX += AngleDl;
                    break;
                case Keys.S:
                    AngleX -= AngleDl;
                    break;
                case Keys.D:
                    AngleY += AngleDl;
                    break;
                case Keys.A:
                    AngleY -= AngleDl;
                    break;
                case Keys.E:
                    AngleZ += AngleDl;
                    break;
                case Keys.Q:
                    AngleZ -= AngleDl;
                    break;
                case Keys.R:
                    AngleX = 0;
                    AngleY = 0;
                    AngleZ = 0;
                    break;
            }
            glControl1.Invalidate();
        }

        private void glControl1_Resize(object sender, EventArgs e)
        {
            GL.Viewport(0, 0, glControl1.Width, glControl1.Height);
            //SetupProjection();
            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadIdentity();
            MathHelper.DegreesToRadians(45.0f);
            //GL.LoadMatrix(ref perspective);
            GL.MatrixMode(MatrixMode.Modelview);

            glControl1.Invalidate();
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            if (glControl1 != null)
            {
                glControl1.Width = this.ClientSize.Width - 20;
                glControl1.Height = this.ClientSize.Height - 20;

                glControl1.Location = new System.Drawing.Point(10, 10);
            }
        }
    }
}
