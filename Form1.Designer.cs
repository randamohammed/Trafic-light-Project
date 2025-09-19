namespace Trafic_light_Project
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.ctlrtraficlightProject1 = new Trafic_light_Project.ctlrtraficlightProject();
            this.ctlrtraficlightProject2 = new Trafic_light_Project.ctlrtraficlightProject();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Trafic_light_Project.Properties.Resources.street;
            this.pictureBox1.Location = new System.Drawing.Point(-1, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1103, 534);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // ctlrtraficlightProject1
            // 
            this.ctlrtraficlightProject1.CurrentLight = Trafic_light_Project.ctlrtraficlightProject.LightEnum.Red;
            this.ctlrtraficlightProject1.GreenTime = 20;
            this.ctlrtraficlightProject1.Location = new System.Drawing.Point(1009, 25);
            this.ctlrtraficlightProject1.Name = "ctlrtraficlightProject1";
            this.ctlrtraficlightProject1.OrenegeTime = 10;
            this.ctlrtraficlightProject1.RedTime = 10;
            this.ctlrtraficlightProject1.Size = new System.Drawing.Size(72, 171);
            this.ctlrtraficlightProject1.TabIndex = 9;
            this.ctlrtraficlightProject1.OrangeLightOn += new System.EventHandler<Trafic_light_Project.ctlrtraficlightProject.TraficLightEventArgs>(this.ctlrtraficlightProject1_OrangeLightOn);
            // 
            // ctlrtraficlightProject2
            // 
            this.ctlrtraficlightProject2.CurrentLight = Trafic_light_Project.ctlrtraficlightProject.LightEnum.Green;
            this.ctlrtraficlightProject2.GreenTime = 20;
            this.ctlrtraficlightProject2.Location = new System.Drawing.Point(1009, 315);
            this.ctlrtraficlightProject2.Name = "ctlrtraficlightProject2";
            this.ctlrtraficlightProject2.OrenegeTime = 10;
            this.ctlrtraficlightProject2.RedTime = 10;
            this.ctlrtraficlightProject2.Size = new System.Drawing.Size(72, 171);
            this.ctlrtraficlightProject2.TabIndex = 10;
            this.ctlrtraficlightProject2.OrangeLightOn += new System.EventHandler<Trafic_light_Project.ctlrtraficlightProject.TraficLightEventArgs>(this.ctlrtraficlightProject2_OrangeLightOn);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1114, 555);
            this.Controls.Add(this.ctlrtraficlightProject2);
            this.Controls.Add(this.ctlrtraficlightProject1);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private ctlrtraficlightProject ctlrtraficlightProject1;
        private ctlrtraficlightProject ctlrtraficlightProject2;
    }
}

