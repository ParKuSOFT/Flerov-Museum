using System;
using System.Windows.Forms;

using System.Drawing.Imaging;
using OpenTK;
using OpenTK.Graphics.OpenGL;
using System.Drawing;
using static System.Net.Mime.MediaTypeNames;

namespace Example_2_1
{
    public partial class Form1 : Form
    {
        // Углы поворота камеры
        float AngleX = 0;
        float AngleY = 0;
        //float AngleZ = 0;
        const float AngleDl = 2;

        // Позиция камеры (для перемещения по комнате)
        float cameraX = 0;
        float cameraY = 0;
        float cameraZ = -2;
        const float moveSpeed = 0.3f;

        const float lookSpeed = 2.0f;


        // ID для разных текстур
        int texWallID;      // Текстура для стен
        int texFloorID;     // Текстура для пола
        int texCeilingID;   // Текстура для потолка
        int texPaintingID0;  // Текстура для картины
        int texPaintingID1;  // Текстура для картины
        int texPaintingID2;  // Текстура для картины
        int texPaintingID3;  // Текстура для картины

        int texPosterID0;

        int texTextID0; // ути
        int texTextID1; // флеров
        int texTextID2; // ути в дубне

        int UTIID0;
        int UTIID1;

        int texLetter0;
        int texLetter1;
        int texLetter2;

        // Флаги загрузки текстур
        bool textureLoaded = false;
        bool multiTextureMode = true;

        //Размеры комнаты (ширина X, высота Y, длина Z)
        float roomWidth = 5.0f;   // По оси X (ширина)
        float roomHeight = 2.5f;   // По оси Y (высота)
        float roomLength = 5.0f;  // По оси Z (длина) 


        int LoadTexture(string filePath)
        {
            try
            {
                if (!System.IO.File.Exists(filePath))
                {
                    return 0;
                }

                using (Bitmap bitmap = new Bitmap(filePath))
                {
                    int texID = GL.GenTexture();
                    GL.BindTexture(TextureTarget.Texture2D, texID);

                    BitmapData data = bitmap.LockBits(
                        new Rectangle(0, 0, bitmap.Width, bitmap.Height),
                        ImageLockMode.ReadOnly,
                        System.Drawing.Imaging.PixelFormat.Format32bppArgb);

                    GL.TexImage2D(
                        TextureTarget.Texture2D,
                        0,
                        PixelInternalFormat.Rgba,
                        data.Width,
                        data.Height,
                        0,
                        OpenTK.Graphics.OpenGL.PixelFormat.Bgra,
                        PixelType.UnsignedByte,
                        data.Scan0);

                    bitmap.UnlockBits(data);

                    GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear);
                    GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);
                    GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.Repeat);
                    GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)TextureWrapMode.Repeat);

                    GL.GenerateMipmap(GenerateMipmapTarget.Texture2D);

                    return texID;
                }
            }
            catch
            {
                return 0;
            }
        }

        private void SetupLights()
        {
            GL.Enable(EnableCap.Lighting);
            GL.Enable(EnableCap.Light0);
            GL.Enable(EnableCap.Normalize);

            //Основной свет (люстра в центре потолка)
            float[] light0Pos = { 0.0f, roomHeight - 0.2f, 0.0f, 1.0f };
            float[] light0Ambient = { 0.2f, 0.2f, 0.2f, 1.0f };
            float[] light0Diffuse = { 1.0f, 1.0f, 1.0f, 1.0f };
            float[] light0Specular = { 1.0f, 1.0f, 1.0f, 1.0f };

            GL.Light(LightName.Light0, LightParameter.Position, light0Pos);
            GL.Light(LightName.Light0, LightParameter.Ambient, light0Ambient);
            GL.Light(LightName.Light0, LightParameter.Diffuse, light0Diffuse);
            GL.Light(LightName.Light0, LightParameter.Specular, light0Specular);

            //Дополнительный свет для подсветки картины
            GL.Enable(EnableCap.Light1);
            float[] light1Pos = { 2.0f, roomHeight - 0.4f, - roomLength + 0.5f, 2.0f };
            float[] light1Diffuse = { 0.8f, 0.8f, 1.0f, 1.0f };

            GL.Light(LightName.Light1, LightParameter.Position, light1Pos);
            GL.Light(LightName.Light1, LightParameter.Ambient, light1Diffuse);

            GL.Enable(EnableCap.Light2);
            float[] light2Pos = { -2.0f, roomHeight - 0.4f, -roomLength + 0.5f, -2.0f };
            float[] light2Diffuse = { 0.8f, 0.8f, 1.0f, 1.0f };

            GL.Light(LightName.Light2, LightParameter.Position, light2Pos);
            GL.Light(LightName.Light2, LightParameter.Ambient, light2Diffuse);

            //Дополнительный свет в конце длинной комнаты
            //GL.Enable(EnableCap.Light2);
            //float[] light2Pos = { 0.0f, 2.0f, roomLength - 1.0f, 1.0f };
            //float[] light2Diffuse = { 1.0f, 0.9f, 0.7f, 1.0f }; // Теплый свет

            //GL.Light(LightName.Light2, LightParameter.Position, light2Pos);
            //GL.Light(LightName.Light2, LightParameter.Diffuse, light2Diffuse);
        }


        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            glControl1.Width = this.Width - 40;
            glControl1.Height = this.Height - 40;

            // Загружаем текстуры
            texWallID = LoadTexture("Wall0.jpg");        // Текстура для стен
            texFloorID = LoadTexture("Flour0.jpg");      // Текстура для пола
            texCeilingID = LoadTexture("FloursUp0.jpg");  // Текстура для потолка

            texPaintingID0 = LoadTexture("Flerov0.jpg"); // Текстура для картины
            texPaintingID1 = LoadTexture("Fleorov1.jpg"); // Текстура для картины
            texPaintingID2 = LoadTexture("Fleorov2.jpeg"); // Текстура для картины
            texPaintingID3 = LoadTexture("Fleorov3.jpeg"); // Текстура для картины

            texPosterID0 = LoadTexture("Opis1.jpg");

            texTextID0 = LoadTexture("Text0.jpg");
            texTextID1 = LoadTexture("Text1.jpg");
            texTextID2 = LoadTexture("Text2.jpg");

            UTIID0 = LoadTexture("UTI0.jpg");
            UTIID1 = LoadTexture("UTI1.jpg");

            texLetter0 = LoadTexture("Letter0.jpg");
            texLetter1 = LoadTexture("Letter1.jpg");
            texLetter2 = LoadTexture("Letter2.jpg");

            // Проверяем, загружена ли хотя бы одна текстура
            textureLoaded = (texWallID != 0);

            // Настройка освещения
            SetupLights();

            // Включаем тест глубины
            GL.Enable(EnableCap.DepthTest);

            // ОТКЛЮЧАЕМ ОТСЕЧЕНИЕ ГРАНЕЙ - чтобы видеть внутренность комнаты
            GL.Disable(EnableCap.CullFace);

            // Настройка материала
            float[] matSpecular = { 0.5f, 0.5f, 0.5f, 1.0f };
            float matShininess = 32.0f;
            GL.Material(MaterialFace.Front, MaterialParameter.Specular, matSpecular);
            GL.Material(MaterialFace.Front, MaterialParameter.Shininess, matShininess);

        }

        private void DrawTexturedRoom()
        {
            //Используем отдельные размеры для каждой оси
            float w = roomWidth;   // ширина (X)
            float h = roomHeight;  // высота (Y)
            float l = roomLength;  // длина (Z)

            //Количество повторений текстуры с учетом пропорций
            float repeatX_Wall = 10.0f;      // для стен по горизонтали
            float repeatY_Wall = 5.0f;      // для стен по вертикали
            float repeatX_Floor = 10.0f;      // для пола вдоль длины
            float repeatY_Floor = 10.0f;      // для пола поперек

            // Включаем текстурирование
            GL.Enable(EnableCap.Texture2D);

            // --- ЗАДНЯЯ СТЕНА (Z-) ---
            if (texWallID != 0)
                GL.BindTexture(TextureTarget.Texture2D, texWallID);

            GL.Begin(PrimitiveType.Quads);
            GL.Normal3(0f, 0f, 1f);
            GL.TexCoord2(0, 0); GL.Vertex3(-w, -h, -l);
            GL.TexCoord2(repeatX_Wall, 0); GL.Vertex3(w, -h, -l);
            GL.TexCoord2(repeatX_Wall, repeatY_Wall); GL.Vertex3(w, h, -l);
            GL.TexCoord2(0, repeatY_Wall); GL.Vertex3(-w, h, -l);
            GL.End();

            // --- ПЕРЕДНЯЯ СТЕНА (Z+) ---
            GL.Begin(PrimitiveType.Quads);
            GL.Normal3(0f, 0f, -1f);
            GL.TexCoord2(0, 0); GL.Vertex3(-w, -h, l);
            GL.TexCoord2(0, repeatY_Wall); GL.Vertex3(-w, h, l);
            GL.TexCoord2(repeatX_Wall, repeatY_Wall); GL.Vertex3(w, h, l);
            GL.TexCoord2(repeatX_Wall, 0); GL.Vertex3(w, -h, l);
            GL.End();

            // --- ЛЕВАЯ СТЕНА (X-) ---
            GL.Begin(PrimitiveType.Quads);
            GL.Normal3(1f, 0f, 0f);
            GL.TexCoord2(0, 0); GL.Vertex3(-w, -h, -l);
            GL.TexCoord2(repeatX_Wall * (l / w), 0); GL.Vertex3(-w, -h, l);  // Учитываем длину
            GL.TexCoord2(repeatX_Wall * (l / w), repeatY_Wall); GL.Vertex3(-w, h, l);
            GL.TexCoord2(0, repeatY_Wall); GL.Vertex3(-w, h, -l);
            GL.End();

            // --- ПРАВАЯ СТЕНА (X+) ---
            GL.Begin(PrimitiveType.Quads);
            GL.Normal3(-1f, 0f, 0f);
            GL.TexCoord2(0, 0); GL.Vertex3(w, -h, -l);
            GL.TexCoord2(0, repeatY_Wall); GL.Vertex3(w, h, -l);
            GL.TexCoord2(repeatX_Wall * (l / w), repeatY_Wall); GL.Vertex3(w, h, l);
            GL.TexCoord2(repeatX_Wall * (l / w), 0); GL.Vertex3(w, -h, l);
            GL.End();

            // --- ПОЛ (Y-) ---
            if (texFloorID != 0 && multiTextureMode)
                GL.BindTexture(TextureTarget.Texture2D, texFloorID);

            GL.Begin(PrimitiveType.Quads);
            GL.Normal3(0f, 1f, 0f);
            GL.TexCoord2(0, 0); GL.Vertex3(-w, -h, -l);
            GL.TexCoord2(repeatX_Floor, 0); GL.Vertex3(-w, -h, l);
            GL.TexCoord2(repeatX_Floor, repeatY_Floor); GL.Vertex3(w, -h, l);
            GL.TexCoord2(0, repeatY_Floor); GL.Vertex3(w, -h, -l);
            GL.End();

            // --- ПОТОЛОК (Y+) ---
            if (texCeilingID != 0 && multiTextureMode)
                GL.BindTexture(TextureTarget.Texture2D, texCeilingID);

            GL.Begin(PrimitiveType.Quads);
            GL.Normal3(0f, -1f, 0f);
            GL.TexCoord2(0, 0); GL.Vertex3(-w, h, -l);
            GL.TexCoord2(repeatX_Floor, 0); GL.Vertex3(w, h, -l);
            GL.TexCoord2(repeatX_Floor, repeatY_Floor); GL.Vertex3(w, h, l);
            GL.TexCoord2(0, repeatY_Floor); GL.Vertex3(-w, h, l);
            GL.End();

            // --- РИСУЕМ КАРТИНУ НА ПРАВОЙ СТЕНЕ (X+) ---
            if (texPaintingID0 != 0)
            {
                GL.BindTexture(TextureTarget.Texture2D, texPaintingID0);

                // Параметры картины
                float paintingWidth = 3f;   // Ширина картины
                float paintingHeight = 3f;  // Высота картины
                float paintingY = 1.5f;        // Высота от пола
                float paintingZ = 2.0f;        // Центр по Z (сдвинута вглубь комнаты)

                // Картина на правой стене (X = w)
                GL.Begin(PrimitiveType.Quads);
                GL.Normal3(-1f, 0f, 0f); // Нормаль внутрь комнаты

                // Используем текстурные координаты 0-1 (без повторения)
                GL.TexCoord2(0, 1); GL.Vertex3(w - 0.05f, -h + paintingY, paintingZ - paintingWidth / 2);
                GL.TexCoord2(1, 1); GL.Vertex3(w - 0.05f, -h + paintingY, paintingZ + paintingWidth / 2);
                GL.TexCoord2(1, 0); GL.Vertex3(w - 0.05f, -h + paintingY + paintingHeight, paintingZ + paintingWidth / 2);
                GL.TexCoord2(0, 0); GL.Vertex3(w - 0.05f, -h + paintingY + paintingHeight, paintingZ - paintingWidth / 2);
                GL.End();

                // Рамка для картины
                GL.Disable(EnableCap.Texture2D);
                GL.Color3(0.6f, 0.4f, 0.2f); // Коричневая рамка


                DrawFrame(w, h, l, paintingWidth, paintingHeight, paintingY, w - 0.07f, paintingZ);
                

                GL.Enable(EnableCap.Texture2D);
            }

            if (texPaintingID1 != 0)
            {
                GL.BindTexture(TextureTarget.Texture2D, texPaintingID2);

                // Параметры картины
                float paintingWidth = 2f;   // Ширина картины
                float paintingHeight = 3f;  // Высота картины
                float paintingY = 1.5f;        // Высота от пола
                float paintingZ = 2.0f;        // Центр по Z (сдвинута вглубь комнаты)

                // Картина на правой стене (X = w)
                GL.Begin(PrimitiveType.Quads);
                GL.Normal3(1f, 0f, 0f); // Нормаль внутрь комнаты

                // Используем текстурные координаты 0-1 (без повторения)
                GL.TexCoord2(1, 1); GL.Vertex3(-w + 0.05f, -h + paintingY, paintingZ - paintingWidth / 2);
                GL.TexCoord2(0, 1); GL.Vertex3(- w + 0.05f, -h + paintingY, paintingZ + paintingWidth / 2);
                GL.TexCoord2(0, 0); GL.Vertex3(- w + 0.05f, -h + paintingY + paintingHeight, paintingZ + paintingWidth / 2);
                GL.TexCoord2(1, 0); GL.Vertex3(- w + 0.05f, -h + paintingY + paintingHeight, paintingZ - paintingWidth / 2);
                GL.End();

                // Рамка для картины
                GL.Disable(EnableCap.Texture2D);
                GL.Color3(0.6f, 0.4f, 0.2f); // Коричневая рамка


                DrawFrame(w, h, l, paintingWidth, paintingHeight, paintingY, - w + 0.07f, paintingZ);


                GL.Enable(EnableCap.Texture2D);
            }

            if (texPaintingID2 != 0)
            {
                GL.BindTexture(TextureTarget.Texture2D, texPaintingID1);

                // Параметры картины
                float paintingWidth = 2f;   // Ширина картины
                float paintingHeight = 3f;  // Высота картины
                float paintingY = 1.5f;        // Высота от пола
                float paintingZ = -2.0f;        // Центр по Z (сдвинута вглубь комнаты)

                // Картина на правой стене (X = w)
                GL.Begin(PrimitiveType.Quads);
                GL.Normal3(-1f, 0f, 0f); // Нормаль внутрь комнаты

                // Используем текстурные координаты 0-1 (без повторения)
                GL.TexCoord2(0, 1); GL.Vertex3(w - 0.05f, -h + paintingY, paintingZ - paintingWidth / 2);
                GL.TexCoord2(1, 1); GL.Vertex3(w - 0.05f, -h + paintingY, paintingZ + paintingWidth / 2);
                GL.TexCoord2(1, 0); GL.Vertex3(w - 0.05f, -h + paintingY + paintingHeight, paintingZ + paintingWidth / 2);
                GL.TexCoord2(0, 0); GL.Vertex3(w - 0.05f, -h + paintingY + paintingHeight, paintingZ - paintingWidth / 2);
                GL.End();

                // Рамка для картины
                GL.Disable(EnableCap.Texture2D);
                GL.Color3(0.6f, 0.4f, 0.2f); // Коричневая рамка


                DrawFrame(w, h, l, paintingWidth, paintingHeight, paintingY, w - 0.07f, paintingZ);


                GL.Enable(EnableCap.Texture2D);
            }

            if (texPaintingID3 != 0)
            {
                GL.BindTexture(TextureTarget.Texture2D, texPaintingID3);

                // Параметры картины
                float paintingWidth = 3f;   // Ширина картины
                float paintingHeight = 3f;  // Высота картины
                float paintingY = 1.5f;        // Высота от пола
                float paintingZ = -2.0f;        // Центр по Z (сдвинута вглубь комнаты)

                // Картина на правой стене (X = w)
                GL.Begin(PrimitiveType.Quads);
                GL.Normal3(1f, 0f, 0f); // Нормаль внутрь комнаты

                // Используем текстурные координаты 0-1 (без повторения)
                GL.TexCoord2(1, 1); GL.Vertex3(-w + 0.05f, -h + paintingY, paintingZ - paintingWidth / 2);
                GL.TexCoord2(0, 1); GL.Vertex3(-w + 0.05f, -h + paintingY, paintingZ + paintingWidth / 2);
                GL.TexCoord2(0, 0); GL.Vertex3(-w + 0.05f, -h + paintingY + paintingHeight, paintingZ + paintingWidth / 2);
                GL.TexCoord2(1, 0); GL.Vertex3(-w + 0.05f, -h + paintingY + paintingHeight, paintingZ - paintingWidth / 2);
                GL.End();

                // Рамка для картины
                GL.Disable(EnableCap.Texture2D);
                GL.Color3(0.6f, 0.4f, 0.2f); // Коричневая рамка


                DrawFrame(w, h, l, paintingWidth, paintingHeight, paintingY, -w + 0.07f, paintingZ);


                GL.Enable(EnableCap.Texture2D);
            }

            if(texPosterID0 != 0)
            {
                GL.BindTexture(TextureTarget.Texture2D, texPosterID0);

                // Параметры картины
                float paintingWidth = 0.05f;   // Ширина картины
                float paintingHeight = 4f;  // Высота картины
                float paintingY = 0.5f;        // Высота от пола
                float paintingZ = 2.0f;        // Центр по Z (сдвинута вглубь комнаты)

                // Картина на правой стене (X = w)
                GL.Begin(PrimitiveType.Quads);
                GL.Normal3(0f, 0f, 1f); // Нормаль внутрь комнаты

                // Используем текстурные координаты 0-1 (без повторения)
                GL.TexCoord2(0, 0); GL.Vertex3(- w - paintingWidth / 2 + 1, -h + paintingY + paintingHeight, -l + 0.05f);
                GL.TexCoord2(1, 0); GL.Vertex3(w + paintingWidth / 2 - 1, -h + paintingY + paintingHeight, -l + 0.05f);
                GL.TexCoord2(1, 1); GL.Vertex3(w + paintingWidth / 2 -1, -h + paintingY, -l + 0.05f);
                GL.TexCoord2(0, 1); GL.Vertex3(-w - paintingWidth / 2 + 1, -h + paintingY, -l + 0.05f);
                GL.End();

                GL.Enable(EnableCap.Texture2D);
            }

            if (texTextID0 != 0)
            {
                GL.BindTexture(TextureTarget.Texture2D, texTextID0);

                // Параметры картины
                float paintingWidth = 1.75f;   // Ширина картины
                float paintingHeight = 0.5f;  // Высота картины
                float paintingY = 0.5f;        // Высота от пола
                float paintingZ = 2.0f;        // Центр по Z (сдвинута вглубь комнаты)

                // Картина на правой стене (X = w)
                GL.Begin(PrimitiveType.Quads);
                GL.Normal3(0f, 0f, -1f); // Нормаль внутрь комнаты

                // Используем текстурные координаты 0-1 (без повторения)
                GL.TexCoord2(1, 0); GL.Vertex3(2.75, -h + paintingY + paintingHeight, l - 0.05f);
                GL.TexCoord2(0, 0); GL.Vertex3(2.75 + paintingWidth, -h + paintingY + paintingHeight, l - 0.05f);
                GL.TexCoord2(0, 1); GL.Vertex3(2.75 + paintingWidth, -h + paintingY, l - 0.05f);
                GL.TexCoord2(1, 1); GL.Vertex3(2.75, -h + paintingY, l - 0.05f);
                GL.End();

                GL.Enable(EnableCap.Texture2D);
            }

            if (UTIID0 != 0)
            {
                GL.BindTexture(TextureTarget.Texture2D, UTIID0);

                // Параметры картины
                float paintingWidth = 1.75f;   // Ширина картины
                float paintingHeight = 2f;  // Высота картины
                float paintingY = 2f;        // Высота от пола
                float paintingZ = 2.0f;        // Центр по Z (сдвинута вглубь комнаты)

                // Картина на правой стене (X = w)
                GL.Begin(PrimitiveType.Quads);
                GL.Normal3(0f, 0f, -1f); // Нормаль внутрь комнаты

                // Используем текстурные координаты 0-1 (без повторения)
                GL.TexCoord2(1, 0); GL.Vertex3(2.75, -h + paintingY + paintingHeight, l - 0.05f);
                GL.TexCoord2(0, 0); GL.Vertex3(2.75 + paintingWidth, -h + paintingY + paintingHeight, l - 0.05f);
                GL.TexCoord2(0, 1); GL.Vertex3(2.75 + paintingWidth, -h + paintingY, l - 0.05f);
                GL.TexCoord2(1, 1); GL.Vertex3(2.75, -h + paintingY, l - 0.05f);
                GL.End();

                GL.Enable(EnableCap.Texture2D);
            }

            if (texTextID2 != 0)
            {
                GL.BindTexture(TextureTarget.Texture2D, texTextID2);

                // Параметры картины
                float paintingWidth = 1.75f;   // Ширина картины
                float paintingHeight = 0.5f;  // Высота картины
                float paintingY = 0.5f;        // Высота от пола
                float paintingZ = 2.0f;        // Центр по Z (сдвинута вглубь комнаты)

                // Картина на правой стене (X = w)
                GL.Begin(PrimitiveType.Quads);
                GL.Normal3(0f, 0f, -1f); // Нормаль внутрь комнаты

                // Используем текстурные координаты 0-1 (без повторения)
                GL.TexCoord2(0, 0); GL.Vertex3(-2.75, -h + paintingY + paintingHeight, l - 0.05f);
                GL.TexCoord2(1, 0); GL.Vertex3(-(2.75 + paintingWidth), -h + paintingY + paintingHeight, l - 0.05f);
                GL.TexCoord2(1, 1); GL.Vertex3(-(2.75 + paintingWidth), -h + paintingY, l - 0.05f);
                GL.TexCoord2(0, 1); GL.Vertex3(-2.75, -h + paintingY, l - 0.05f);
                GL.End();

                GL.Enable(EnableCap.Texture2D);
            }

            if (UTIID1 != 0)
            {
                GL.BindTexture(TextureTarget.Texture2D, UTIID1);

                // Параметры картины
                float paintingWidth = 1.75f;   // Ширина картины
                float paintingHeight = 2f;  // Высота картины
                float paintingY = 2f;        // Высота от пола
                float paintingZ = 2.0f;        // Центр по Z (сдвинута вглубь комнаты)

                // Картина на правой стене (X = w)
                GL.Begin(PrimitiveType.Quads);
                GL.Normal3(0f, 0f, -1f); // Нормаль внутрь комнаты

                // Используем текстурные координаты 0-1 (без повторения)
                GL.TexCoord2(0, 0); GL.Vertex3(-2.75, -h + paintingY + paintingHeight, l - 0.05f);
                GL.TexCoord2(1, 0); GL.Vertex3(-(2.75 + paintingWidth), -h + paintingY + paintingHeight, l - 0.05f);
                GL.TexCoord2(1, 1); GL.Vertex3(-(2.75 + paintingWidth), -h + paintingY, l - 0.05f);
                GL.TexCoord2(0, 1); GL.Vertex3(-2.75, -h + paintingY, l - 0.05f);
                GL.End();

                GL.Enable(EnableCap.Texture2D);
            }

            if (texLetter0 != 0)
            {
                GL.BindTexture(TextureTarget.Texture2D, texLetter0);

                // Параметры картины
                float paintingWidth = 2.5f;   // Ширина картины
                float paintingHeight = 2f;  // Высота картины
                float paintingY = 2f;        // Высота от пола
                float paintingZ = 2.0f;        // Центр по Z (сдвинута вглубь комнаты)

                // Картина на правой стене (X = w)
                GL.Begin(PrimitiveType.Quads);
                GL.Normal3(0f, 0f, -1f); // Нормаль внутрь комнаты

                // Используем текстурные координаты 0-1 (без повторения)
                GL.TexCoord2(0, 0); GL.Vertex3(-0.15, -h + paintingY + paintingHeight, l - 0.05f);
                GL.TexCoord2(1, 0); GL.Vertex3(-(0.15 + paintingWidth), -h + paintingY + paintingHeight, l - 0.05f);
                GL.TexCoord2(1, 1); GL.Vertex3(-(0.15 + paintingWidth), -h + paintingY, l - 0.05f);
                GL.TexCoord2(0, 1); GL.Vertex3(-0.15, -h + paintingY, l - 0.05f);
                GL.End();

                GL.Enable(EnableCap.Texture2D);
            }

            if (texLetter1 != 0)
            {
                GL.BindTexture(TextureTarget.Texture2D, texLetter1);

                // Параметры картины
                float paintingWidth = 2f;   // Ширина картины
                float paintingHeight = 1f;  // Высота картины
                float paintingY = 3f;        // Высота от пола
                float paintingZ = 2.0f;        // Центр по Z (сдвинута вглубь комнаты)

                // Картина на правой стене (X = w)
                GL.Begin(PrimitiveType.Quads);
                GL.Normal3(0f, 0f, -1f); // Нормаль внутрь комнаты

                // Используем текстурные координаты 0-1 (без повторения)
                GL.TexCoord2(1, 0); GL.Vertex3(0.15, -h + paintingY + paintingHeight, l - 0.05f);
                GL.TexCoord2(0, 0); GL.Vertex3((0.15 + paintingWidth), -h + paintingY + paintingHeight, l - 0.05f);
                GL.TexCoord2(0, 1); GL.Vertex3((0.15 + paintingWidth), -h + paintingY, l - 0.05f);
                GL.TexCoord2(1, 1); GL.Vertex3(0.15, -h + paintingY, l - 0.05f);
                GL.End();

                GL.Enable(EnableCap.Texture2D);
            }
            if (texLetter2 != 0)
            {
                GL.BindTexture(TextureTarget.Texture2D, texLetter2);

                // Параметры картины
                float paintingWidth = 2f;   // Ширина картины
                float paintingHeight = 1f;  // Высота картины
                float paintingY = 1.8f;        // Высота от пола
                float paintingZ = 2.0f;        // Центр по Z (сдвинута вглубь комнаты)

                // Картина на правой стене (X = w)
                GL.Begin(PrimitiveType.Quads);
                GL.Normal3(0f, 0f, -1f); // Нормаль внутрь комнаты

                // Используем текстурные координаты 0-1 (без повторения)
                GL.TexCoord2(1, 0); GL.Vertex3(0.15, -h + paintingY + paintingHeight, l - 0.05f);
                GL.TexCoord2(0, 0); GL.Vertex3((0.15 + paintingWidth), -h + paintingY + paintingHeight, l - 0.05f);
                GL.TexCoord2(0, 1); GL.Vertex3((0.15 + paintingWidth), -h + paintingY, l - 0.05f);
                GL.TexCoord2(1, 1); GL.Vertex3(0.15, -h + paintingY, l - 0.05f);
                GL.End();

                GL.Enable(EnableCap.Texture2D);
            }

            GL.Disable(EnableCap.Texture2D);

            DrawStand(h);
            DrawUTI();
        }



        void DrawStand(float h)
        {
            float r = 0.5f;
            int segments = 12;
            for (int i = 0; i < segments; i++)
            {
                float x = (float)Math.Cos(360.0 / segments * i) * r;
                float y = (float)Math.Sin(360.0 / segments * i) * r;
                float x1 = (float)Math.Cos(360.0 / segments * (i - 1)) * r;
                float y1 = (float)Math.Sin(360.0 / segments * (i - 1)) * r;
                GL.Begin(PrimitiveType.Quads);
                GL.Normal3(CalculateNormal(new Vector3(x1, -h, y1), new Vector3(x, -1.1f, y), new Vector3(x1, -1.1f, y1)));
                GL.Vertex3(x1, -h, y1);
                GL.Vertex3(x1, -1.1f, y1);
                GL.Vertex3(x, -1.1f, y);
                GL.Vertex3(x, -h, y);
                GL.End();
            }


            GL.Begin(PrimitiveType.Quads);
            //
            GL.Normal3(CalculateNormal(new Vector3(-r - 0.07f, -h, -r - 0.07f), new Vector3(-r - 0.07f, -h, r + 0.07f), new Vector3(-r, -h + 0.1f, r)));
            GL.Vertex3(-r - 0.07f, -h, -r - 0.07f);
            GL.Vertex3(-r - 0.07f, -h, r + 0.07f);
            GL.Vertex3(-r, -h + 0.1f, r);
            GL.Vertex3(-r, -h + 0.1f, -r);
            //
            GL.Normal3(CalculateNormal(new Vector3(r + 0.07f, -h, r + 0.07f), new Vector3(r + 0.07f, -h, -r - 0.07f), new Vector3(r, -h + 0.1f, r)));
            GL.Vertex3(r + 0.07f, -h, -r - 0.07f);
            GL.Vertex3(r + 0.07f, -h, r + 0.07f);
            GL.Vertex3(r, -h + 0.1f, r);
            GL.Vertex3(r, -h + 0.1f, -r);
            //
            GL.Normal3(CalculateNormal(new Vector3(-r - 0.07f, -h, r + 0.07f), new Vector3(r + 0.07f, -h, r + 0.07f), new Vector3(-r, -h + 0.1f, r)));
            GL.Vertex3(r + 0.07f, -h, r + 0.07f);
            GL.Vertex3(-r - 0.07f, -h, r + 0.07f);
            GL.Vertex3(-r, -h + 0.1f, r);
            GL.Vertex3(r, -h + 0.1f, r);
            //
            GL.Normal3(CalculateNormal(new Vector3(r + 0.07f, -h, -r - 0.07f), new Vector3(-r - 0.07f, -h, -r - 0.07f), new Vector3(-r, -h + 0.1f, -r)));
            GL.Vertex3(r + 0.07f, -h, -r - 0.07f);
            GL.Vertex3(-r - 0.07f, -h, -r - 0.07f);
            GL.Vertex3(-r, -h + 0.1f, -r);
            GL.Vertex3(r, -h + 0.1f, -r);

            //
            GL.Normal3(0.0f, 1.0f, 0.0f);
            GL.Vertex3(-r, -h + 0.1f, -r);
            GL.Vertex3(-r, -h + 0.1f, r);
            GL.Vertex3(r, -h + 0.1f, r);
            GL.Vertex3(r, -h + 0.1f, -r);

            //
            GL.Normal3(0.0f, -1.0f, 0.0f);
            GL.Vertex3(-r, -1 - 0.1f, -r);
            GL.Vertex3(-r, -1 - 0.1f, r);
            GL.Vertex3(r, -1 - 0.1f, r);
            GL.Vertex3(r, -1 - 0.1f, -r);

            //
            GL.Normal3(CalculateNormal(new Vector3(-r - 0.07f, -1, -r - 0.07f), new Vector3(-r - 0.07f, -1, r + 0.07f), new Vector3(-r, -1 - 0.1f, r)));
            GL.Vertex3(-r - 0.07f, -1, -r - 0.07f);
            GL.Vertex3(-r - 0.07f, -1, r + 0.07f);
            GL.Vertex3(-r, -1 - 0.1f, r);
            GL.Vertex3(-r, -1 - 0.1f, -r);
            //
            GL.Normal3(CalculateNormal(new Vector3(r + 0.07f, -1, -r - 0.07f), new Vector3(r + 0.07f, -1, r + 0.07f), new Vector3(r, -1 - 0.1f, r)));
            GL.Vertex3(r + 0.07f, -1, -r - 0.07f);
            GL.Vertex3(r + 0.07f, -1, r + 0.07f);
            GL.Vertex3(r, -1 - 0.1f, r);
            GL.Vertex3(r, -1 - 0.1f, -r);
            //
            GL.Normal3(CalculateNormal(new Vector3(r + 0.07f, -1, r + 0.07f), new Vector3(-r - 0.07f, -1, r + 0.07f), new Vector3(-r, -1 - 0.1f, r)));
            GL.Vertex3(r + 0.07f, -1, r + 0.07f);
            GL.Vertex3(-r - 0.07f, -1, r + 0.07f);
            GL.Vertex3(-r, -1 - 0.1f, r);
            GL.Vertex3(r, -1 - 0.1f, r);
            //
            GL.Normal3(CalculateNormal(new Vector3(r + 0.07f, -1, -r - 0.07f), new Vector3(-r - 0.07f, -1, -r - 0.07f), new Vector3(-r, -1 - 0.1f, -r)));
            GL.Vertex3(r + 0.07f, -1, -r - 0.07f);
            GL.Vertex3(-r - 0.07f, -1, -r - 0.07f);
            GL.Vertex3(-r, -1 - 0.1f, -r);
            GL.Vertex3(r, -1 - 0.1f, -r);

            //
            GL.Normal3(1.0f, 0.0f, 0.0f);
            GL.Vertex3(r + 0.07f, -1.0f, -r - 0.07f);
            GL.Vertex3(r + 0.07f, -1.0f, r + 0.07f);
            GL.Vertex3(r + 0.07f, -0.9f, r + 0.07f);
            GL.Vertex3(r + 0.07f, -0.9f, -r - 0.07f);
            //
            GL.Normal3(-1.0f, 0.0f, 0.0f);
            GL.Vertex3(-r - 0.07f, -1.0f, -r - 0.07f);
            GL.Vertex3(-r - 0.07f, -1.0f, r + 0.07f);
            GL.Vertex3(-r - 0.07f, -0.9, r + 0.07f);
            GL.Vertex3(-r - 0.07f, -0.9f, -r - 0.07f);
            //
            GL.Normal3(0.0f, 0.0f, 1.0f);
            GL.Vertex3(-r - 0.07f, -1.0f, r + 0.07f);
            GL.Vertex3(r + 0.07f, -1.0f, r + 0.07f);
            GL.Vertex3(r + 0.07f, -0.9f, r + 0.07f);
            GL.Vertex3(-r - 0.07f, -0.9f, r + 0.07f);
            //
            GL.BindTexture(TextureTarget.Texture2D, texTextID0);
            GL.Normal3(0.0f, 0.0f, -1.0f);
            GL.Vertex3(-r - 0.07f, -1.0f, -r - 0.07f);
            GL.Vertex3(r + 0.07f, -1.0f, -r - 0.07f);
            GL.Vertex3(r + 0.07f, -0.9f, -r - 0.07f);
            GL.Vertex3(-r - 0.07f, -0.9f, -r - 0.07f);
            GL.Disable(EnableCap.Texture2D);
            //
            GL.Normal3(0f, 1f, 0f);
            GL.Vertex3(-r - 0.07f, -0.9f, -r - 0.07f);
            GL.Vertex3(-r - 0.07f, -0.9f, r + 0.07f);
            GL.Vertex3(r + 0.07f, -0.9f, r + 0.07f);
            GL.Vertex3(r + 0.07f, -0.9f, -r - 0.07f);

            GL.End();
        }

        void DrawUTI()
        {
            int segments = 36;
            float radius = 0.1f;
            float height = 0.1f;

            float x11 = -0.5f;

            for (int i = 0; i < segments; i++)
            {
                double angle1 = 2 * Math.PI * i / segments;
                double angle2 = 2 * Math.PI * (i + 1) / segments;

                float x1 = (float)(radius * Math.Cos(angle1));
                float z1 = (float)(radius * Math.Sin(angle1));
                float x2 = (float)(radius * Math.Cos(angle2));
                float z2 = (float)(radius * Math.Sin(angle2));

                GL.Begin(PrimitiveType.Quads);
                GL.Normal3(CalculateNormal(new Vector3(x1, 0, z1), new Vector3(x1, height, z1), new Vector3(x2, height, z2)));
                GL.Vertex3(x1 + x11, -0.7f, z1);
                GL.Vertex3(x1 + x11, -0.7f + height, z1);
                GL.Vertex3(x2 + x11, -0.7f + height, z2);
                GL.Vertex3(x2 + x11, -0.7f, z2);
                GL.End();

                GL.Begin(PrimitiveType.Triangles);
                GL.Normal3(0.0f, 1.0f, 0.0f);
                GL.Vertex3(x1 + x11, -0.7f + height, z1);
                GL.Vertex3(x2 + x11, -0.7f + height, z2);
                GL.Vertex3(0.0f + x11, -0.7f + height, 0.0f);

                GL.Normal3(0.0f, -1.0f, 0.0f);
                GL.Vertex3(x1 + x11, -0.7f, z1);
                GL.Vertex3(x2 + x11, -0.7f, z2);
                GL.Vertex3(0.0f + x11, -0.7f, 0.0f);
                GL.End();
            }

            radius = 0.07f;
            height = 0.05f;
            float y11 = 0.1f;

            for (int i = 0; i < segments; i++)
            {
                double angle1 = 2 * Math.PI * i / segments;
                double angle2 = 2 * Math.PI * (i + 1) / segments;

                float x1 = (float)(radius * Math.Cos(angle1));
                float z1 = (float)(radius * Math.Sin(angle1));
                float x2 = (float)(radius * Math.Cos(angle2));
                float z2 = (float)(radius * Math.Sin(angle2));

                GL.Begin(PrimitiveType.Quads);
                GL.Normal3(CalculateNormal(new Vector3(x1, 0, z1), new Vector3(x1, height, z1), new Vector3(x2, height, z2)));
                GL.Vertex3(x1 + x11, -0.7f + y11, z1);
                GL.Vertex3(x1 + x11, -0.7f + height + y11, z1);
                GL.Vertex3(x2 + x11, -0.7f + height + y11, z2);
                GL.Vertex3(x2 + x11, -0.7f + y11, z2);
                GL.End();

                GL.Begin(PrimitiveType.Triangles);
                GL.Normal3(0.0f, 1.0f, 0.0f);
                GL.Vertex3(x1 + x11, -0.7f + height + y11, z1);
                GL.Vertex3(x2 + x11, -0.7f + height + y11, z2);
                GL.Vertex3(0.0f + x11, -0.7f + height + y11, 0.0f);

                GL.Normal3(0.0f, -1.0f, 0.0f);
                GL.Vertex3(x1 + x11, -0.7f + y11, z1);
                GL.Vertex3(x2 + x11, -0.7f + y11, z2);
                GL.Vertex3(0.0f + x11, -0.7f + y11, 0.0f);
                GL.End();
            }

            radius = 0.045f;
            height = 0.05f;
            x11 = -x11;
            y11 = 0;

            for (int i = 0; i < segments; i++)
            {
                double angle1 = 2 * Math.PI * i / segments;
                double angle2 = 2 * Math.PI * (i + 1) / segments;

                float x1 = (float)(radius * Math.Cos(angle1));
                float z1 = (float)(radius * Math.Sin(angle1));
                float x2 = (float)(radius * Math.Cos(angle2));
                float z2 = (float)(radius * Math.Sin(angle2));

                GL.Begin(PrimitiveType.Quads);
                GL.Normal3(CalculateNormal(new Vector3(x1, 0, z1), new Vector3(x1, height, z1), new Vector3(x2, height, z2)));
                GL.Vertex3(x1 + x11, -0.7f + y11, z1);
                GL.Vertex3(x1 + x11, -0.7f + height + y11, z1);
                GL.Vertex3(x2 + x11, -0.7f + height + y11, z2);
                GL.Vertex3(x2 + x11, -0.7f + y11, z2);
                GL.End();

                GL.Begin(PrimitiveType.Triangles);
                GL.Normal3(0.0f, 1.0f, 0.0f);
                GL.Vertex3(x1 + x11, -0.7f + height + y11, z1);
                GL.Vertex3(x2 + x11, -0.7f + height + y11, z2);
                GL.Vertex3(0.0f + x11, -0.7f + height + y11, 0.0f);

                GL.Normal3(0.0f, -1.0f, 0.0f);
                GL.Vertex3(x1 + x11, -0.7f + y11, z1);
                GL.Vertex3(x2 + x11, -0.7f + y11, z2);
                GL.Vertex3(0.0f + x11, -0.7f + y11, 0.0f);
                GL.End();
            }

            // правая прямая
            radius = 0.025f;
            height = 0.5f;
            x11 = 0;
            float z11 = -0.25f;
            y11 = radius;

            for (int i = 0; i < segments; i++)
            {
                double angle1 = 2 * Math.PI * i / segments;
                double angle2 = 2 * Math.PI * (i + 1) / segments;

                float x1 = (float)(radius * Math.Cos(angle1));
                float z1 = (float)(radius * Math.Sin(angle1));
                float x2 = (float)(radius * Math.Cos(angle2));
                float z2 = (float)(radius * Math.Sin(angle2));

                GL.Begin(PrimitiveType.Quads);
                GL.Normal3(CalculateNormal(new Vector3(x1, 0, z1), new Vector3(x1, height, z1), new Vector3(x2, height, z2)));
                GL.Vertex3(x11 - height / 2, -0.7f + y11 + x1, z1 + z11);
                GL.Vertex3(x11 + height / 2, -0.7f + y11 + x1, z1 + z11);
                GL.Vertex3(x11 + height / 2, -0.7f + y11 + x2, z2 + z11);
                GL.Vertex3(x11 - height / 2, -0.7f + y11 + x2, z2 + z11);
                GL.End();

                GL.Begin(PrimitiveType.Triangles);
                GL.Normal3(0.0f, 1.0f, 0.0f);
                GL.Vertex3(x11 - height / 2, -0.7f + x1 + y11, z1 + z11);
                GL.Vertex3(x11 - height / 2, -0.7f + x2 + y11, z2 + z11);
                GL.Vertex3(x11 - height / 2, -0.7f + y11 + radius, 0.0f + z11);

                GL.Normal3(0.0f, -1.0f, 0.0f);
                GL.Vertex3(x11 + height / 2, -0.7f + y11 + x1, z1 + z11);
                GL.Vertex3(x11 + height / 2, -0.7f + y11 + x2, z2 + z11);
                GL.Vertex3(x11 + height / 2, -0.7f + y11 + radius, 0.0f + z11);
                GL.End();
            }

            // левая прямая
            z11 = 0.25f;

            for (int i = 0; i < segments; i++)
            {
                double angle1 = 2 * Math.PI * i / segments;
                double angle2 = 2 * Math.PI * (i + 1) / segments;

                float x1 = (float)(radius * Math.Cos(angle1));
                float z1 = (float)(radius * Math.Sin(angle1));
                float x2 = (float)(radius * Math.Cos(angle2));
                float z2 = (float)(radius * Math.Sin(angle2));

                GL.Begin(PrimitiveType.Quads);
                GL.Normal3(CalculateNormal(new Vector3(x1, 0, z1), new Vector3(x1, height, z1), new Vector3(x2, height, z2)));
                GL.Vertex3(x11 - height / 2, -0.7f + y11 + x1, z1 + z11);
                GL.Vertex3(x11 + height / 2, -0.7f + y11 + x1, z1 + z11);
                GL.Vertex3(x11 + height / 2, -0.7f + y11 + x2, z2 + z11);
                GL.Vertex3(x11 - height / 2, -0.7f + y11 + x2, z2 + z11);
                GL.End();
            }

            // левая косая
            z11 = 0.25f;

            for (int i = 0; i < segments; i++)
            {
                double angle1 = 2 * Math.PI * i / segments;
                double angle2 = 2 * Math.PI * (i + 1) / segments;

                float x1 = (float)(radius * Math.Cos(angle1));
                float z1 = (float)(radius * Math.Sin(angle1));
                float x2 = (float)(radius * Math.Cos(angle2));
                float z2 = (float)(radius * Math.Sin(angle2));

                GL.Begin(PrimitiveType.Quads);
                GL.Normal3(CalculateNormal(new Vector3(x1, 0, z1), new Vector3(x1, height, z1), new Vector3(x2, height, z2)));
                GL.Vertex3(x11 + height / 2, -0.7f + y11 + x1, z1 + z11);
                GL.Vertex3(x11 + 0.5, -0.7f + y11 + x1, z1);
                GL.Vertex3(x11 + 0.5, -0.7f + y11 + x2, z2);
                GL.Vertex3(x11 + height / 2, -0.7f + y11 + x2, z2 + z11);
                GL.End();

                GL.Begin(PrimitiveType.Quads);
                GL.Normal3(CalculateNormal(new Vector3(x1, 0, z1), new Vector3(x1, height, z1), new Vector3(x2, height, z2)));
                GL.Vertex3(x11 - height / 2, -0.7f + y11 + x1, z1 + z11);
                GL.Vertex3(x11 - 0.5, -0.7f + y11 + x1, z1);
                GL.Vertex3(x11 - 0.5, -0.7f + y11 + x2, z2);
                GL.Vertex3(x11 - height / 2, -0.7f + y11 + x2, z2 + z11);
                GL.End();
            }

            // правая косая
            z11 = -0.25f;

            for (int i = 0; i < segments; i++)
            {
                double angle1 = 2 * Math.PI * i / segments;
                double angle2 = 2 * Math.PI * (i + 1) / segments;

                float x1 = (float)(radius * Math.Cos(angle1));
                float z1 = (float)(radius * Math.Sin(angle1));
                float x2 = (float)(radius * Math.Cos(angle2));
                float z2 = (float)(radius * Math.Sin(angle2));

                GL.Begin(PrimitiveType.Quads);
                GL.Normal3(CalculateNormal(new Vector3(x1, 0, z1), new Vector3(x1, height, z1), new Vector3(x2, height, z2)));
                GL.Vertex3(x11 - height / 2, -0.7f + y11 + x1, z1 + z11);
                GL.Vertex3(x11 - 0.5f, -0.7f + y11 + x1, z1);
                GL.Vertex3(x11 - 0.5f, -0.7f + y11 + x2, z2);
                GL.Vertex3(x11 - height / 2, -0.7f + y11 + x2, z2 + z11);
                GL.End();

                GL.Begin(PrimitiveType.Quads);
                GL.Normal3(CalculateNormal(new Vector3(x1, 0, z1), new Vector3(x1, height, z1), new Vector3(x2, height, z2)));
                GL.Vertex3(x11 + height / 2, -0.7f + y11 + x1, z1 + z11);
                GL.Vertex3(x11 + 0.5f, -0.7f + y11 + x1, z1);
                GL.Vertex3(x11 + 0.5f, -0.7f + y11 + x2, z2);
                GL.Vertex3(x11 + height / 2, -0.7f + y11 + x2, z2 + z11);
                GL.End();
            }

            // 
        }

        private Vector3 CalculateNormal(Vector3 v1, Vector3 v2, Vector3 v3)
        {
            Vector3 side1 = v2 - v1;
            Vector3 side2 = v3 - v1;
            Vector3 normal = Vector3.Cross(side1, side2);
            normal.Normalize();
            return normal;
        }

        void DrawFrame(float w, float h, float l, float paintingWidth, float paintingHeight, float paintingY, float paintingX, float paintingZ)
        {
            // Верхняя планка
            GL.Begin(PrimitiveType.Quads);
            GL.Vertex3(paintingX, -h + paintingY + paintingHeight + 0.05f, paintingZ - paintingWidth / 2 - 0.05f);
            GL.Vertex3(paintingX, -h + paintingY + paintingHeight + 0.05f, paintingZ + paintingWidth / 2 + 0.05f);
            GL.Vertex3(paintingX, -h + paintingY + paintingHeight - 0.05f, paintingZ + paintingWidth / 2 + 0.05f);
            GL.Vertex3(paintingX, -h + paintingY + paintingHeight - 0.05f, paintingZ - paintingWidth / 2 - 0.05f);
            GL.End();

            // Нижняя планка
            GL.Begin(PrimitiveType.Quads);
            GL.Vertex3(paintingX, -h + paintingY + 0.05f, paintingZ - paintingWidth / 2 - 0.05f);
            GL.Vertex3(paintingX, -h + paintingY + 0.05f, paintingZ + paintingWidth / 2 + 0.05f);
            GL.Vertex3(paintingX, -h + paintingY - 0.05f, paintingZ + paintingWidth / 2 + 0.05f);
            GL.Vertex3(paintingX, -h + paintingY - 0.05f, paintingZ - paintingWidth / 2 - 0.05f);
            GL.End();

            // Левая планка
            GL.Begin(PrimitiveType.Quads);
            GL.Vertex3(paintingX, -h + paintingY + paintingHeight + 0.05f, paintingZ + paintingWidth / 2 - 0.05f);
            GL.Vertex3(paintingX, -h + paintingY  + paintingHeight  + 0.05f, paintingZ + paintingWidth / 2 + 0.05f);
            GL.Vertex3(paintingX, -h + paintingY - 0.05f, paintingZ + paintingWidth / 2 + 0.05f);
            GL.Vertex3(paintingX, -h + paintingY - 0.05f, paintingZ + paintingWidth / 2 - 0.05f);
            GL.End();

            // Левая планка
            GL.Begin(PrimitiveType.Quads);
            GL.Vertex3(paintingX, -h + paintingY + paintingHeight + 0.05f, paintingZ - paintingWidth / 2 - 0.05f);
            GL.Vertex3(paintingX, -h + paintingY + paintingHeight + 0.05f, paintingZ - paintingWidth / 2 + 0.05f);
            GL.Vertex3(paintingX, -h + paintingY - 0.05f, paintingZ - paintingWidth / 2 + 0.05f);
            GL.Vertex3(paintingX, -h + paintingY - 0.05f, paintingZ - paintingWidth / 2 - 0.05f);
            GL.End();
        }

        private void DrawLights()
        {
            GL.Disable(EnableCap.Lighting);
            GL.Disable(EnableCap.Texture2D);

            // Люстра в центре потолка
            GL.Color3(1.0f, 1.0f, 0.8f);
            GL.PushMatrix();
            GL.Translate(0.0f, roomHeight - 0.2f, 0.0f);
            DrawSphere(0.2f);
            GL.PopMatrix();

            // Светильник у картины
            GL.Color3(0.8f, 0.9f, 1.0f);
            GL.PushMatrix();
            GL.Translate(roomWidth - 0.5f, 2.0f, 2.0f);
            DrawSphere(0.15f);
            GL.PopMatrix();

            //Светильник в конце комнаты
            GL.Color3(1.0f, 0.9f, 0.7f); // Теплый свет
            GL.PushMatrix();
            GL.Translate(0.0f, 2.0f, roomLength - 1.0f);
            DrawSphere(0.2f);
            GL.PopMatrix();

            GL.Enable(EnableCap.Lighting);
        }

        private void DrawSphere(float radius)
        {
            int segments = 16;
            for (int i = 0; i < segments; i++)
            {
                float theta1 = (float)i / segments * (float)Math.PI * 2;
                float theta2 = (float)(i + 1) / segments * (float)Math.PI * 2;

                GL.Begin(PrimitiveType.TriangleStrip);
                for (int j = 0; j <= segments; j++)
                {
                    float phi = (float)j / segments * (float)Math.PI;

                    float x1 = radius * (float)Math.Sin(phi) * (float)Math.Cos(theta1);
                    float y1 = radius * (float)Math.Cos(phi);
                    float z1 = radius * (float)Math.Sin(phi) * (float)Math.Sin(theta1);

                    float x2 = radius * (float)Math.Sin(phi) * (float)Math.Cos(theta2);
                    float y2 = radius * (float)Math.Cos(phi);
                    float z2 = radius * (float)Math.Sin(phi) * (float)Math.Sin(theta2);

                    GL.Vertex3(x1, y1, z1);
                    GL.Vertex3(x2, y2, z2);
                }
                GL.End();
            }
        }

        private Matrix4 BuildCamera()
        {
            float ry = AngleY * (float)Math.PI / 180f;
            float rx = AngleX * (float)Math.PI / 180f;

            float fx = (float)(Math.Sin(ry) * Math.Cos(rx));
            float fy = -(float)Math.Sin(rx);
            float fz = (float)(Math.Cos(ry) * Math.Cos(rx));

            return Matrix4.LookAt(cameraX, cameraY, cameraZ, cameraX + fx, cameraY + fy, cameraZ + fz, 0.0f, 1.0f, 0.0f);
        }

        private void glControl1_Paint(object sender, PaintEventArgs e)
        {
            GL.ClearColor(0.1f, 0.1f, 0.2f, 1.0f);
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            // Устанавливаем камеру ВНУТРИ комнаты
            GL.LoadIdentity();

            Matrix4 lookAt = BuildCamera(); 

            // Загружаем матрицу вида
            GL.LoadMatrix(ref lookAt);


            // Включаем освещение
            GL.Enable(EnableCap.Lighting);
            GL.Enable(EnableCap.Light0);
            GL.Enable(EnableCap.Light1);
            GL.Enable(EnableCap.Light2);

            // Рисуем комнату
            DrawTexturedRoom();

            // Рисуем источники света
            //DrawLights();

            GL.Flush();
            glControl1.SwapBuffers();
        }

        private void glControl1_KeyDown(object sender, KeyEventArgs e)
        {
            // Проверяем модификаторы для ускорения
            float currentSpeed = moveSpeed;
            if (e.Shift)
                currentSpeed *= 2;
            if (e.Control)
                currentSpeed /= 2;

            // Сохраняем старую позицию для проверки столкновений
            float oldX = cameraX;
            float oldY = cameraY;
            float oldZ = cameraZ;

            switch (e.KeyCode)
            {
                // --- ПОВОРОТЫ ---
                case Keys.S:
                    AngleX += AngleDl;
                    break;
                case Keys.W:
                    AngleX -= AngleDl;
                    break;
                case Keys.A:
                    AngleY += AngleDl;
                    break;
                case Keys.D:
                    AngleY -= AngleDl;
                    break;

                // --- ПЕРЕМЕЩЕНИЕ ---
                case Keys.NumPad8:
                    // Движение вперед по направлению взгляда
                    cameraX += currentSpeed * (float)Math.Sin(AngleY * Math.PI / 180);
                    cameraZ += currentSpeed * (float)Math.Cos(AngleY * Math.PI / 180);
                    break;
                case Keys.NumPad2:
                    // Движение назад
                    cameraX -= currentSpeed * (float)Math.Sin(AngleY * Math.PI / 180);
                    cameraZ -= currentSpeed * (float)Math.Cos(AngleY * Math.PI / 180);
                    break;
                case Keys.NumPad6:
                    // Движение влево (перпендикулярно взгляду)
                    cameraX -= currentSpeed * (float)Math.Cos(AngleY * Math.PI / 180);
                    cameraZ += currentSpeed * (float)Math.Sin(AngleY * Math.PI / 180);
                    break;
                case Keys.NumPad4:
                    // Движение вправо
                    cameraX += currentSpeed * (float)Math.Cos(AngleY * Math.PI / 180);
                    cameraZ -= currentSpeed * (float)Math.Sin(AngleY * Math.PI / 180);
                    break;
                case Keys.NumPad1:
                    // Подняться выше
                    cameraY += currentSpeed;
                    break;
                case Keys.NumPad3:
                    // Опуститься ниже
                    cameraY -= currentSpeed;
                    break;

                // --- СБРОС ---
                case Keys.R:
                    AngleX = 0;
                    AngleY = 0;
                    //AngleZ = 0;
                    cameraX = 0;
                    cameraY = 0;
                    cameraZ = 0;
                    break;

                // --- ПОКАЗАТЬ КООРДИНАТЫ ---
                case Keys.C:
                    MessageBox.Show($"Позиция: X={cameraX:F2}, Y={cameraY:F2}, Z={cameraZ:F2}\n" +
                                   $"Поворот: X={AngleX:F0}°, Y={AngleY:F0}°\n" + //, Z={AngleZ:F0}°
                                   $"Размеры: X:[{-roomWidth:F1}..{roomWidth:F1}], " +
                                   $"Y:[{-roomHeight:F1}..{roomHeight:F1}], " +
                                   $"Z:[{-roomLength:F1}..{roomLength:F1}]");
                    break;
            }

            // Проверка столкновения со стенами с учетом разных размеров
            float marginX = roomWidth - 0.3f;
            float marginY = roomHeight - 0.3f;
            float marginZ = roomLength - 0.3f;

            if (Math.Abs(cameraX) > marginX || Math.Abs(cameraY) > marginY || Math.Abs(cameraZ) > marginZ)
            {
                cameraX = oldX;
                cameraY = oldY;
                cameraZ = oldZ;
            }

            if (Math.Abs(cameraX) < 1f && Math.Abs(cameraZ) < 1f)
            {
                cameraX = oldX;
                cameraY = oldY;
                cameraZ = oldZ;
            }
            // Проверка столкновения с объектом

            glControl1.Invalidate();
        }

        private void glControl1_Resize(object sender, EventArgs e)
        {
            GL.Viewport(0, 0, glControl1.Width, glControl1.Height);

            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadIdentity();

            Matrix4 perspective = Matrix4.CreatePerspectiveFieldOfView(
                MathHelper.DegreesToRadians(70.0f),
                glControl1.Width / (float)glControl1.Height,
                0.1f,
                100.0f);
            GL.LoadMatrix(ref perspective);

            GL.MatrixMode(MatrixMode.Modelview);
            glControl1.Invalidate();
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            glControl1.Width = this.Width - 40;
            glControl1.Height = this.Height - 40;
        }

    }
}
