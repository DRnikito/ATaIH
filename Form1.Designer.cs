namespace ATaIH
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.imageBox1 = new Emgu.CV.UI.ImageBox();
            this.imageBox2 = new Emgu.CV.UI.ImageBox();
            this.btnLoadImage = new System.Windows.Forms.Button();
            this.btnScale = new System.Windows.Forms.Button();
            this.btnShear = new System.Windows.Forms.Button();
            this.btnRotate = new System.Windows.Forms.Button();
            this.btnReflect = new System.Windows.Forms.Button();
            this.btnSelectPoints = new System.Windows.Forms.Button();
            this.btnApplyHomography = new System.Windows.Forms.Button();
            this.txtScaleX = new System.Windows.Forms.TextBox();
            this.txtScaleY = new System.Windows.Forms.TextBox();
            this.txtShear = new System.Windows.Forms.TextBox();
            this.txtAngle = new System.Windows.Forms.TextBox();
            this.chkBilinearFilter = new System.Windows.Forms.CheckBox();
            this.comboBoxReflection = new System.Windows.Forms.ComboBox();
            this.lblScaleX = new System.Windows.Forms.Label();
            this.lblScaleY = new System.Windows.Forms.Label();
            this.lblShear = new System.Windows.Forms.Label();
            this.lblAngle = new System.Windows.Forms.Label();
            this.lblReflection = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.imageBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imageBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // imageBox1
            // 
            this.imageBox1.Location = new System.Drawing.Point(12, 12);
            this.imageBox1.Name = "imageBox1";
            this.imageBox1.Size = new System.Drawing.Size(350, 300);
            this.imageBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.imageBox1.TabIndex = 2;
            this.imageBox1.TabStop = false;
            // 
            // imageBox2
            // 
            this.imageBox2.Location = new System.Drawing.Point(380, 12);
            this.imageBox2.Name = "imageBox2";
            this.imageBox2.Size = new System.Drawing.Size(350, 300);
            this.imageBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.imageBox2.TabIndex = 3;
            this.imageBox2.TabStop = false;
            // 
            // btnLoadImage
            // 
            this.btnLoadImage.Location = new System.Drawing.Point(12, 330);
            this.btnLoadImage.Name = "btnLoadImage";
            this.btnLoadImage.Size = new System.Drawing.Size(100, 30);
            this.btnLoadImage.TabIndex = 4;
            this.btnLoadImage.Text = "Загрузить";
            this.btnLoadImage.UseVisualStyleBackColor = true;
            this.btnLoadImage.Click += new System.EventHandler(this.btnLoadImage_Click);
            // 
            // btnScale
            // 
            this.btnScale.Location = new System.Drawing.Point(12, 370);
            this.btnScale.Name = "btnScale";
            this.btnScale.Size = new System.Drawing.Size(100, 30);
            this.btnScale.TabIndex = 5;
            this.btnScale.Text = "Масштаб";
            this.btnScale.UseVisualStyleBackColor = true;
            this.btnScale.Click += new System.EventHandler(this.btnScale_Click);
            // 
            // btnShear
            // 
            this.btnShear.Location = new System.Drawing.Point(12, 410);
            this.btnShear.Name = "btnShear";
            this.btnShear.Size = new System.Drawing.Size(100, 30);
            this.btnShear.TabIndex = 6;
            this.btnShear.Text = "Сдвиг";
            this.btnShear.UseVisualStyleBackColor = true;
            this.btnShear.Click += new System.EventHandler(this.btnShear_Click);
            // 
            // btnRotate
            // 
            this.btnRotate.Location = new System.Drawing.Point(12, 450);
            this.btnRotate.Name = "btnRotate";
            this.btnRotate.Size = new System.Drawing.Size(100, 30);
            this.btnRotate.TabIndex = 7;
            this.btnRotate.Text = "Поворот";
            this.btnRotate.UseVisualStyleBackColor = true;
            this.btnRotate.Click += new System.EventHandler(this.btnRotate_Click);
            // 
            // btnReflect
            // 
            this.btnReflect.Location = new System.Drawing.Point(12, 490);
            this.btnReflect.Name = "btnReflect";
            this.btnReflect.Size = new System.Drawing.Size(100, 30);
            this.btnReflect.TabIndex = 8;
            this.btnReflect.Text = "Отражение";
            this.btnReflect.UseVisualStyleBackColor = true;
            this.btnReflect.Click += new System.EventHandler(this.btnReflect_Click);
            // 
            // btnSelectPoints
            // 
            this.btnSelectPoints.Location = new System.Drawing.Point(380, 330);
            this.btnSelectPoints.Name = "btnSelectPoints";
            this.btnSelectPoints.Size = new System.Drawing.Size(120, 30);
            this.btnSelectPoints.TabIndex = 9;
            this.btnSelectPoints.Text = "Выбрать точки";
            this.btnSelectPoints.UseVisualStyleBackColor = true;
            this.btnSelectPoints.Click += new System.EventHandler(this.btnSelectPoints_Click);
            // 
            // btnApplyHomography
            // 
            this.btnApplyHomography.Location = new System.Drawing.Point(510, 330);
            this.btnApplyHomography.Name = "btnApplyHomography";
            this.btnApplyHomography.Size = new System.Drawing.Size(120, 30);
            this.btnApplyHomography.TabIndex = 10;
            this.btnApplyHomography.Text = "Гомография";
            this.btnApplyHomography.UseVisualStyleBackColor = true;
            this.btnApplyHomography.Click += new System.EventHandler(this.btnApplyHomography_Click);
            // 
            // txtScaleX
            // 
            this.txtScaleX.Location = new System.Drawing.Point(180, 375);
            this.txtScaleX.Name = "txtScaleX";
            this.txtScaleX.Size = new System.Drawing.Size(60, 20);
            this.txtScaleX.TabIndex = 11;
            this.txtScaleX.Text = "1.5";
            // 
            // txtScaleY
            // 
            this.txtScaleY.Location = new System.Drawing.Point(298, 375);
            this.txtScaleY.Name = "txtScaleY";
            this.txtScaleY.Size = new System.Drawing.Size(60, 20);
            this.txtScaleY.TabIndex = 12;
            this.txtScaleY.Text = "1.5";
            // 
            // txtShear
            // 
            this.txtShear.Location = new System.Drawing.Point(180, 415);
            this.txtShear.Name = "txtShear";
            this.txtShear.Size = new System.Drawing.Size(60, 20);
            this.txtShear.TabIndex = 13;
            this.txtShear.Text = "0.25";
            // 
            // txtAngle
            // 
            this.txtAngle.Location = new System.Drawing.Point(180, 455);
            this.txtAngle.Name = "txtAngle";
            this.txtAngle.Size = new System.Drawing.Size(60, 20);
            this.txtAngle.TabIndex = 14;
            this.txtAngle.Text = "30";
            // 
            // chkBilinearFilter
            // 
            this.chkBilinearFilter.AutoSize = true;
            this.chkBilinearFilter.Location = new System.Drawing.Point(380, 370);
            this.chkBilinearFilter.Name = "chkBilinearFilter";
            this.chkBilinearFilter.Size = new System.Drawing.Size(151, 17);
            this.chkBilinearFilter.TabIndex = 15;
            this.chkBilinearFilter.Text = "Билинейная фильтрация";
            this.chkBilinearFilter.UseVisualStyleBackColor = true;
            // 
            // comboBoxReflection
            // 
            this.comboBoxReflection.FormattingEnabled = true;
            this.comboBoxReflection.Location = new System.Drawing.Point(200, 495);
            this.comboBoxReflection.Name = "comboBoxReflection";
            this.comboBoxReflection.Size = new System.Drawing.Size(120, 21);
            this.comboBoxReflection.TabIndex = 16;
            // 
            // lblScaleX
            // 
            this.lblScaleX.AutoSize = true;
            this.lblScaleX.Location = new System.Drawing.Point(130, 378);
            this.lblScaleX.Name = "lblScaleX";
            this.lblScaleX.Size = new System.Drawing.Size(47, 13);
            this.lblScaleX.TabIndex = 17;
            this.lblScaleX.Text = "Scale X:";
            // 
            // lblScaleY
            // 
            this.lblScaleY.AutoSize = true;
            this.lblScaleY.Location = new System.Drawing.Point(250, 378);
            this.lblScaleY.Name = "lblScaleY";
            this.lblScaleY.Size = new System.Drawing.Size(47, 13);
            this.lblScaleY.TabIndex = 18;
            this.lblScaleY.Text = "Scale Y:";
            // 
            // lblShear
            // 
            this.lblShear.AutoSize = true;
            this.lblShear.Location = new System.Drawing.Point(130, 418);
            this.lblShear.Name = "lblShear";
            this.lblShear.Size = new System.Drawing.Size(40, 13);
            this.lblShear.TabIndex = 19;
            this.lblShear.Text = "Сдвиг:";
            // 
            // lblAngle
            // 
            this.lblAngle.AutoSize = true;
            this.lblAngle.Location = new System.Drawing.Point(130, 458);
            this.lblAngle.Name = "lblAngle";
            this.lblAngle.Size = new System.Drawing.Size(35, 13);
            this.lblAngle.TabIndex = 20;
            this.lblAngle.Text = "Угол:";
            // 
            // lblReflection
            // 
            this.lblReflection.AutoSize = true;
            this.lblReflection.Location = new System.Drawing.Point(130, 498);
            this.lblReflection.Name = "lblReflection";
            this.lblReflection.Size = new System.Drawing.Size(67, 13);
            this.lblReflection.TabIndex = 21;
            this.lblReflection.Text = "Отражение:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(750, 550);
            this.Controls.Add(this.lblReflection);
            this.Controls.Add(this.lblAngle);
            this.Controls.Add(this.lblShear);
            this.Controls.Add(this.lblScaleY);
            this.Controls.Add(this.lblScaleX);
            this.Controls.Add(this.comboBoxReflection);
            this.Controls.Add(this.chkBilinearFilter);
            this.Controls.Add(this.txtAngle);
            this.Controls.Add(this.txtShear);
            this.Controls.Add(this.txtScaleY);
            this.Controls.Add(this.txtScaleX);
            this.Controls.Add(this.btnApplyHomography);
            this.Controls.Add(this.btnSelectPoints);
            this.Controls.Add(this.btnReflect);
            this.Controls.Add(this.btnRotate);
            this.Controls.Add(this.btnShear);
            this.Controls.Add(this.btnScale);
            this.Controls.Add(this.btnLoadImage);
            this.Controls.Add(this.imageBox2);
            this.Controls.Add(this.imageBox1);
            this.Name = "Form1";
            this.Text = "Аффинные преобразования";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.imageBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imageBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Emgu.CV.UI.ImageBox imageBox1;
        private Emgu.CV.UI.ImageBox imageBox2;
        private System.Windows.Forms.Button btnLoadImage;
        private System.Windows.Forms.Button btnScale;
        private System.Windows.Forms.Button btnShear;
        private System.Windows.Forms.Button btnRotate;
        private System.Windows.Forms.Button btnReflect;
        private System.Windows.Forms.Button btnSelectPoints;
        private System.Windows.Forms.Button btnApplyHomography;
        private System.Windows.Forms.TextBox txtScaleX;
        private System.Windows.Forms.TextBox txtScaleY;
        private System.Windows.Forms.TextBox txtShear;
        private System.Windows.Forms.TextBox txtAngle;
        private System.Windows.Forms.CheckBox chkBilinearFilter;
        private System.Windows.Forms.ComboBox comboBoxReflection;
        private System.Windows.Forms.Label lblScaleX;
        private System.Windows.Forms.Label lblScaleY;
        private System.Windows.Forms.Label lblShear;
        private System.Windows.Forms.Label lblAngle;
        private System.Windows.Forms.Label lblReflection;
    }
}
