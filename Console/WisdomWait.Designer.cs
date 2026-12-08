namespace NaP3
{
    partial class WisdomWait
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WisdomWait));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblCreateWisdom = new System.Windows.Forms.LabelTS();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(126, 150);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(33, 34);
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // lblCreateWisdom
            // 
            this.lblCreateWisdom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCreateWisdom.Image = null;
            this.lblCreateWisdom.Location = new System.Drawing.Point(32, 9);
            this.lblCreateWisdom.Name = "lblCreateWisdom";
            this.lblCreateWisdom.Size = new System.Drawing.Size(221, 138);
            this.lblCreateWisdom.TabIndex = 0;
            this.lblCreateWisdom.Text = resources.GetString("lblCreateWisdom.Text");
            this.lblCreateWisdom.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // WisdomWait
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(284, 201);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblCreateWisdom);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "WisdomWait";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Creating Wisdom";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.LabelTS lblCreateWisdom;
        private System.Windows.Forms.PictureBox pictureBox1;

    }
}