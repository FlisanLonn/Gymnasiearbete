namespace GymnasieArbete
{
    partial class FormLevel2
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
            this.btnNästa = new System.Windows.Forms.Button();
            this.btnTips = new System.Windows.Forms.Button();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblFråga = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tbxSvar = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btnNästa
            // 
            this.btnNästa.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNästa.Location = new System.Drawing.Point(558, 343);
            this.btnNästa.Name = "btnNästa";
            this.btnNästa.Size = new System.Drawing.Size(114, 60);
            this.btnNästa.TabIndex = 20;
            this.btnNästa.Text = "Nästa";
            this.btnNästa.UseVisualStyleBackColor = true;
            this.btnNästa.Click += new System.EventHandler(this.btnNästa_Click_1);
            // 
            // btnTips
            // 
            this.btnTips.Location = new System.Drawing.Point(620, 277);
            this.btnTips.Name = "btnTips";
            this.btnTips.Size = new System.Drawing.Size(52, 26);
            this.btnTips.TabIndex = 19;
            this.btnTips.Text = "Tips";
            this.btnTips.UseVisualStyleBackColor = true;
            // 
            // lblScore
            // 
            this.lblScore.AutoSize = true;
            this.lblScore.Location = new System.Drawing.Point(832, 77);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(53, 16);
            this.lblScore.TabIndex = 18;
            this.lblScore.Text = "Poäng: ";
            // 
            // lblFråga
            // 
            this.lblFråga.AutoSize = true;
            this.lblFråga.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFråga.Location = new System.Drawing.Point(165, 143);
            this.lblFråga.Name = "lblFråga";
            this.lblFråga.Size = new System.Drawing.Size(507, 32);
            this.lblFråga.TabIndex = 17;
            this.lblFråga.Text = "Hur komenterar man många rader kod?";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(152, 241);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 25);
            this.label1.TabIndex = 16;
            this.label1.Text = "Ditt svar:";
            // 
            // tbxSvar
            // 
            this.tbxSvar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbxSvar.Location = new System.Drawing.Point(246, 241);
            this.tbxSvar.Name = "tbxSvar";
            this.tbxSvar.Size = new System.Drawing.Size(426, 30);
            this.tbxSvar.TabIndex = 15;
            // 
            // FormLevel2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(955, 542);
            this.Controls.Add(this.btnNästa);
            this.Controls.Add(this.btnTips);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.lblFråga);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbxSvar);
            this.Name = "FormLevel2";
            this.Text = "FormLevel2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnNästa;
        private System.Windows.Forms.Button btnTips;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblFråga;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbxSvar;
    }
}