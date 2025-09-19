namespace Trafic_light_Project
{
    partial class ctlrtraficlightProject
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lbTimeLight = new System.Windows.Forms.Label();
            this.LightTimer = new System.Windows.Forms.Timer(this.components);
            this.pibtraficlightImage = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pibtraficlightImage)).BeginInit();
            this.SuspendLayout();
            // 
            // lbTimeLight
            // 
            this.lbTimeLight.AutoSize = true;
            this.lbTimeLight.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTimeLight.Location = new System.Drawing.Point(17, 139);
            this.lbTimeLight.Name = "lbTimeLight";
            this.lbTimeLight.Size = new System.Drawing.Size(30, 24);
            this.lbTimeLight.TabIndex = 1;
            this.lbTimeLight.Text = "??";
            // 
            // LightTimer
            // 
            this.LightTimer.Interval = 1000;
            this.LightTimer.Tick += new System.EventHandler(this.LightTimer_Tick);
            // 
            // pibtraficlightImage
            // 
            this.pibtraficlightImage.Image = global::Trafic_light_Project.Properties.Resources.Red;
            this.pibtraficlightImage.Location = new System.Drawing.Point(3, 11);
            this.pibtraficlightImage.Name = "pibtraficlightImage";
            this.pibtraficlightImage.Size = new System.Drawing.Size(55, 134);
            this.pibtraficlightImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pibtraficlightImage.TabIndex = 0;
            this.pibtraficlightImage.TabStop = false;
            // 
            // ctlrtraficlightProject
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lbTimeLight);
            this.Controls.Add(this.pibtraficlightImage);
            this.Name = "ctlrtraficlightProject";
            this.Size = new System.Drawing.Size(72, 171);
            ((System.ComponentModel.ISupportInitialize)(this.pibtraficlightImage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pibtraficlightImage;
        private System.Windows.Forms.Label lbTimeLight;
        private System.Windows.Forms.Timer LightTimer;
    }
}
