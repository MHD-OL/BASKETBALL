namespace Top_Basket
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.top = new System.Windows.Forms.PictureBox();
            this.bucket = new System.Windows.Forms.PictureBox();
            this.skor = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.topdusurucu = new System.Windows.Forms.Timer(this.components);
            this.sure = new System.Windows.Forms.Timer(this.components);
            this.zaman = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.top)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bucket)).BeginInit();
            this.SuspendLayout();
            // 
            // top
            // 
            this.top.Image = global::Top_Basket.Properties.Resources.top;
            this.top.Location = new System.Drawing.Point(345, 118);
            this.top.Name = "top";
            this.top.Size = new System.Drawing.Size(48, 43);
            this.top.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.top.TabIndex = 1;
            this.top.TabStop = false;
            this.top.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // bucket
            // 
            this.bucket.Image = global::Top_Basket.Properties.Resources.kova1;
            this.bucket.Location = new System.Drawing.Point(314, 361);
            this.bucket.Name = "bucket";
            this.bucket.Size = new System.Drawing.Size(79, 77);
            this.bucket.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.bucket.TabIndex = 0;
            this.bucket.TabStop = false;
            // 
            // skor
            // 
            this.skor.AutoSize = true;
            this.skor.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.skor.Location = new System.Drawing.Point(13, 13);
            this.skor.Name = "skor";
            this.skor.Size = new System.Drawing.Size(26, 29);
            this.skor.TabIndex = 2;
            this.skor.Text = "0";
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // topdusurucu
            // 
            this.topdusurucu.Enabled = true;
            this.topdusurucu.Interval = 1;
            this.topdusurucu.Tick += new System.EventHandler(this.topdusurucu_Tick);
            // 
            // sure
            // 
            this.sure.Enabled = true;
            this.sure.Interval = 1000;
            this.sure.Tick += new System.EventHandler(this.sure_Tick);
            // 
            // zaman
            // 
            this.zaman.AutoSize = true;
            this.zaman.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.zaman.Location = new System.Drawing.Point(762, 9);
            this.zaman.Name = "zaman";
            this.zaman.Size = new System.Drawing.Size(26, 29);
            this.zaman.TabIndex = 3;
            this.zaman.Text = "0";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.zaman);
            this.Controls.Add(this.skor);
            this.Controls.Add(this.top);
            this.Controls.Add(this.bucket);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Game";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.top)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bucket)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox bucket;
        private System.Windows.Forms.PictureBox top;
        private System.Windows.Forms.Label skor;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer topdusurucu;
        private System.Windows.Forms.Timer sure;
        private System.Windows.Forms.Label zaman;
    }
}

