using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Emgu.CV.Util;

namespace ATaIH
{
    public partial class Form1 : Form
    {
        private Image<Bgr, byte> sourceImage;
        private Image<Bgr, byte> resultImage;
        private List<PointF> selectedPoints = new List<PointF>();
        private bool isSelectingPoints = false;
        private int maxPoints = 4;

        public Form1()
        {
            InitializeComponent();
            InitializeUI();
            InitializeReflectionComboBox();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InitializeUI();
            InitializeReflectionComboBox();
        }

        private void InitializeUI()
        {
            // Настройка ImageBox
            imageBox1.SizeMode = PictureBoxSizeMode.Zoom;
            imageBox2.SizeMode = PictureBoxSizeMode.Zoom;

            // Обработчик клика мыши для выбора точек
            imageBox1.MouseClick += ImageBox1_MouseClick;
        }

        private void InitializeReflectionComboBox()
        {
            comboBoxReflection.Items.AddRange(new string[]
            {
        "Отражение -1:-1",
        "Отражение -1:1",
        "Отражение 1:-1",
        "Отражение 1:1"
            });
            comboBoxReflection.SelectedIndex = 0;
        }


        #region Загрузка изображения
        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.tiff";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                sourceImage?.Dispose();
                sourceImage = new Image<Bgr, byte>(openFileDialog.FileName);
                imageBox1.Image = sourceImage.Resize(640, 480, Inter.Linear);
                selectedPoints.Clear();
            }
        }
        #endregion

        #region Масштабирование
        private void btnScale_Click(object sender, EventArgs e)
        {
            if (sourceImage == null) return;

            if (float.TryParse(txtScaleX.Text, out float sX) &&
                float.TryParse(txtScaleY.Text, out float sY))
            {
                resultImage?.Dispose();

                if (chkBilinearFilter.Checked)
                {
                    resultImage = ApplyScalingWithBilinear(sourceImage, sX, sY);
                }
                else
                {
                    resultImage = ApplyScaling(sourceImage, sX, sY);
                }

                imageBox2.Image = resultImage.Resize(640, 480, Inter.Linear);
            }
            else
            {
                MessageBox.Show("Введите корректные значения масштабирования!");
            }
        }

        private Image<Bgr, byte> ApplyScaling(Image<Bgr, byte> source, float sX, float sY)
        {
            int newWidth = (int)(source.Width * sX);
            int newHeight = (int)(source.Height * sY);
            var scaledImage = new Image<Bgr, byte>(newWidth, newHeight);

            for (int x = 0; x < source.Width; x++)
            {
                for (int y = 0; y < source.Height; y++)
                {
                    int newX = (int)(x * sX);
                    int newY = (int)(y * sY);

                    if (newX < newWidth && newY < newHeight)
                    {
                        scaledImage[newY, newX] = source[y, x];
                    }
                }
            }

            return scaledImage;
        }

        private Image<Bgr, byte> ApplyScalingWithBilinear(Image<Bgr, byte> source, float sX, float sY)
        {
            int newWidth = (int)(source.Width * sX);
            int newHeight = (int)(source.Height * sY);
            var scaledImage = new Image<Bgr, byte>(newWidth, newHeight);

            for (int newX = 0; newX < newWidth; newX++)
            {
                for (int newY = 0; newY < newHeight; newY++)
                {
                    float srcX = newX / sX;
                    float srcY = newY / sY;

                    var color = BilinearInterpolation(source, srcX, srcY);
                    scaledImage[newY, newX] = color;
                }
            }

            return scaledImage;
        }
        #endregion

        #region Сдвиг
        private void btnShear_Click(object sender, EventArgs e)
        {
            if (sourceImage == null) return;

            if (float.TryParse(txtShear.Text, out float shift))
            {
                resultImage?.Dispose();
                resultImage = ApplyShear(sourceImage, shift);
                imageBox2.Image = resultImage.Resize(640, 480, Inter.Linear);
            }
        }

        private Image<Bgr, byte> ApplyShear(Image<Bgr, byte> source, float shift)
        {
            int maxShift = (int)Math.Abs(shift * source.Height);
            var shearedImage = new Image<Bgr, byte>(source.Width + maxShift, source.Height);

            for (int x = 0; x < source.Width; x++)
            {
                for (int y = 0; y < source.Height; y++)
                {
                    int newX = x + (int)(shift * (source.Height - y));
                    int newY = y;

                    if (newX >= 0 && newX < shearedImage.Width)
                    {
                        shearedImage[newY, newX] = source[y, x];
                    }
                }
            }

            return shearedImage;
        }
        #endregion

        #region Поворот
        private void btnRotate_Click(object sender, EventArgs e)
        {
            if (sourceImage == null) return;

            if (float.TryParse(txtAngle.Text, out float angle))
            {
                resultImage?.Dispose();

                float centerX = sourceImage.Width / 2f;
                float centerY = sourceImage.Height / 2f;

                if (chkBilinearFilter.Checked)
                {
                    resultImage = ApplyRotationWithBilinear(sourceImage, angle, centerX, centerY);
                }
                else
                {
                    resultImage = ApplyRotation(sourceImage, angle, centerX, centerY);
                }

                imageBox2.Image = resultImage.Resize(640, 480, Inter.Linear);
            }
        }

        private Image<Bgr, byte> ApplyRotation(Image<Bgr, byte> source, float angle, float centerX, float centerY)
        {
            double angleRad = angle * Math.PI / 180.0;
            double cosAngle = Math.Cos(angleRad);
            double sinAngle = Math.Sin(angleRad);

            var rotatedImage = new Image<Bgr, byte>(source.Size);

            for (int x = 0; x < source.Width; x++)
            {
                for (int y = 0; y < source.Height; y++)
                {
                    int newX = (int)(cosAngle * (x - centerX) - sinAngle * (y - centerY) + centerX);
                    int newY = (int)(sinAngle * (x - centerX) + cosAngle * (y - centerY) + centerY);

                    if (newX >= 0 && newX < source.Width && newY >= 0 && newY < source.Height)
                    {
                        rotatedImage[newY, newX] = source[y, x];
                    }
                }
            }

            return rotatedImage;
        }

        private Image<Bgr, byte> ApplyRotationWithBilinear(Image<Bgr, byte> source, float angle, float centerX, float centerY)
        {
            double angleRad = -angle * Math.PI / 180.0; // Обратный поворот для интерполяции
            double cosAngle = Math.Cos(angleRad);
            double sinAngle = Math.Sin(angleRad);

            var rotatedImage = new Image<Bgr, byte>(source.Size);

            for (int newX = 0; newX < source.Width; newX++)
            {
                for (int newY = 0; newY < source.Height; newY++)
                {
                    float srcX = (float)(cosAngle * (newX - centerX) - sinAngle * (newY - centerY) + centerX);
                    float srcY = (float)(sinAngle * (newX - centerX) + cosAngle * (newY - centerY) + centerY);

                    var color = BilinearInterpolation(source, srcX, srcY);
                    rotatedImage[newY, newX] = color;
                }
            }

            return rotatedImage;
        }
        #endregion

        #region Отражение
        private void btnReflect_Click(object sender, EventArgs e)
        {
            if (sourceImage == null) return;

            int reflectionType = comboBoxReflection.SelectedIndex;
            resultImage?.Dispose();
            resultImage = ApplyReflection(sourceImage, reflectionType);
            imageBox2.Image = resultImage.Resize(640, 480, Inter.Linear);
        }

        private Image<Bgr, byte> ApplyReflection(Image<Bgr, byte> source, int reflectionType)
        {
            var reflectedImage = new Image<Bgr, byte>(source.Size);

            int qX = 1, qY = 1;
            switch (reflectionType)
            {
                case 0: qX = -1; qY = -1; break; // -1:-1
                case 1: qX = -1; qY = 1; break;  // -1:1
                case 2: qX = 1; qY = -1; break;  // 1:-1
                case 3: qX = 1; qY = 1; break;   // 1:1
            }

            for (int x = 0; x < source.Width; x++)
            {
                for (int y = 0; y < source.Height; y++)
                {
                    int newX = qX == 1 ? x : source.Width - 1 - x;
                    int newY = qY == 1 ? y : source.Height - 1 - y;

                    reflectedImage[newY, newX] = source[y, x];
                }
            }

            return reflectedImage;
        }
        #endregion

        #region Билинейная интерполяция
        private Bgr BilinearInterpolation(Image<Bgr, byte> image, float x, float y)
        {
            if (x < 0 || x >= image.Width - 1 || y < 0 || y >= image.Height - 1)
                return new Bgr(0, 0, 0);

            int floorX = (int)Math.Floor(x);
            int floorY = (int)Math.Floor(y);

            float ratioX = x - floorX;
            float ratioY = y - floorY;
            float inversXratio = 1 - ratioX;
            float inversYratio = 1 - ratioY;

            var p1 = image[floorY, floorX];
            var p2 = image[floorY, floorX + 1];
            var p3 = image[floorY + 1, floorX];
            var p4 = image[floorY + 1, floorX + 1];

            byte blue = (byte)(
                (p1.Blue * inversXratio + p2.Blue * ratioX) * inversYratio +
                (p3.Blue * inversXratio + p4.Blue * ratioX) * ratioY);

            byte green = (byte)(
                (p1.Green * inversXratio + p2.Green * ratioX) * inversYratio +
                (p3.Green * inversXratio + p4.Green * ratioX) * ratioY);

            byte red = (byte)(
                (p1.Red * inversXratio + p2.Red * ratioX) * inversYratio +
                (p3.Red * inversXratio + p4.Red * ratioX) * ratioY);

            return new Bgr(blue, green, red);
        }
        #endregion

        #region Гомография
        private void btnSelectPoints_Click(object sender, EventArgs e)
        {
            selectedPoints.Clear();
            isSelectingPoints = true;
            maxPoints = 4;
            MessageBox.Show("Выберите 4 точки на изображении для гомографии");
        }

        private void ImageBox1_MouseClick(object sender, MouseEventArgs e)
        {
            if (!isSelectingPoints || sourceImage == null) return;

            // Получаем реальные координаты на изображении
            float scaleX = (float)sourceImage.Width / imageBox1.Width;
            float scaleY = (float)sourceImage.Height / imageBox1.Height;

            float realX = e.X * scaleX;
            float realY = e.Y * scaleY;

            selectedPoints.Add(new PointF(realX, realY));

            // Рисуем точку на изображении
            var tempImage = sourceImage.Clone();
            var center = new Point((int)realX, (int)realY);
            CvInvoke.Circle(tempImage, center, 5, new MCvScalar(0, 0, 255), 2);

            imageBox1.Image = tempImage.Resize(640, 480, Inter.Linear);

            if (selectedPoints.Count >= maxPoints)
            {
                isSelectingPoints = false;
                MessageBox.Show("Точки выбраны. Нажмите 'Применить гомографию'");
            }
        }

        private void btnApplyHomography_Click(object sender, EventArgs e)
        {
            if (sourceImage == null || selectedPoints.Count != 4) return;

            var srcPoints = selectedPoints.ToArray();
            var destPoints = new PointF[]
            {
                new PointF(0, 0),
                new PointF(sourceImage.Width - 1, 0),
                new PointF(sourceImage.Width - 1, sourceImage.Height - 1),
                new PointF(0, sourceImage.Height - 1)
            };

            var homographyMatrix = CvInvoke.GetPerspectiveTransform(srcPoints, destPoints);

            resultImage?.Dispose();
            resultImage = new Image<Bgr, byte>(sourceImage.Size);
            CvInvoke.WarpPerspective(sourceImage, resultImage, homographyMatrix, resultImage.Size);

            imageBox2.Image = resultImage.Resize(640, 480, Inter.Linear);
        }
        #endregion

        #region Освобождение ресурсов
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            sourceImage?.Dispose();
            resultImage?.Dispose();
        }
        #endregion
    }
}
