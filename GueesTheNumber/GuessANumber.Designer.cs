namespace GueesTheNumber
{
    partial class GuessANumber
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
            this.Log = new System.Windows.Forms.RichTextBox();
            this.btnClick = new System.Windows.Forms.Button();
            this.Text = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // Log
            // 
            this.Log.Location = new System.Drawing.Point(193, 42);
            this.Log.Name = "Log";
            this.Log.Size = new System.Drawing.Size(150, 144);
            this.Log.TabIndex = 0;
            this.Log.Text = "";
            // 
            // btnClick
            // 
            this.btnClick.Location = new System.Drawing.Point(12, 80);
            this.btnClick.Name = "btnClick";
            this.btnClick.Size = new System.Drawing.Size(142, 106);
            this.btnClick.TabIndex = 1;
            this.btnClick.Text = "Check";
            this.btnClick.UseVisualStyleBackColor = true;
            this.btnClick.Click += new System.EventHandler(this.btnClick_Click);
            // 
            // Text
            // 
            this.Text.Location = new System.Drawing.Point(32, 42);
            this.Text.Name = "Text";
            this.Text.Size = new System.Drawing.Size(100, 20);
            this.Text.TabIndex = 2;
            // 
            // GuessANumber
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(355, 202);
            this.Controls.Add(this.Text);
            this.Controls.Add(this.btnClick);
            this.Controls.Add(this.Log);
            this.Name = "GuessANumber";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RichTextBox Log;
        private System.Windows.Forms.Button btnClick;
        private System.Windows.Forms.TextBox Text;
    }
}

