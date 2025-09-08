namespace QLBH
{
    partial class frmHello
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
            this.LBLHello = new System.Windows.Forms.Label();
            this.BTNexit = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // LBLHello
            // 
            this.LBLHello.AutoSize = true;
            this.LBLHello.Font = new System.Drawing.Font("Comic Sans MS", 28.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLHello.ForeColor = System.Drawing.Color.Teal;
            this.LBLHello.Location = new System.Drawing.Point(161, 84);
            this.LBLHello.Name = "LBLHello";
            this.LBLHello.Size = new System.Drawing.Size(496, 67);
            this.LBLHello.TabIndex = 0;
            this.LBLHello.Text = "Giao diện chào mừng ";
            this.LBLHello.Click += new System.EventHandler(this.label1_Click);
            // 
            // BTNexit
            // 
            this.BTNexit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.BTNexit.Location = new System.Drawing.Point(683, 393);
            this.BTNexit.Name = "BTNexit";
            this.BTNexit.Size = new System.Drawing.Size(75, 34);
            this.BTNexit.TabIndex = 1;
            this.BTNexit.Text = "Đóng";
            this.BTNexit.UseVisualStyleBackColor = true;
            this.BTNexit.Click += new System.EventHandler(this.BTNexit_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(285, 177);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 2;
            this.button2.Text = "Hiện";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(410, 177);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 23);
            this.button3.TabIndex = 3;
            this.button3.Text = "Ẩn";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // frmHello
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.BTNexit);
            this.Controls.Add(this.LBLHello);
            this.Name = "frmHello";
            this.Text = "Chào hỏi";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LBLHello;
        private System.Windows.Forms.Button BTNexit;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
    }
}

