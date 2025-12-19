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
            this.lblFråga = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tbxSvar = new System.Windows.Forms.TextBox();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblFrågeNummer = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnNästa
            // 
            this.btnNästa.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNästa.Location = new System.Drawing.Point(1244, 549);
            this.btnNästa.Name = "btnNästa";
            this.btnNästa.Size = new System.Drawing.Size(147, 75);
            this.btnNästa.TabIndex = 20;
            this.btnNästa.Text = "Nästa";
            this.btnNästa.UseVisualStyleBackColor = true;
            this.btnNästa.Click += new System.EventHandler(this.btnNästa_Click_1);
            // 
            // lblFråga
            // 
            this.lblFråga.AutoSize = true;
            this.lblFråga.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFråga.Location = new System.Drawing.Point(673, 310);
            this.lblFråga.Name = "lblFråga";
            this.lblFråga.Size = new System.Drawing.Size(671, 42);
            this.lblFråga.TabIndex = 17;
            this.lblFråga.Text = "Hur komenterar man många rader kod?";
            this.lblFråga.Click += new System.EventHandler(this.lblFråga_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(721, 434);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(131, 36);
            this.label1.TabIndex = 16;
            this.label1.Text = "Ditt svar:";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // tbxSvar
            // 
            this.tbxSvar.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbxSvar.Location = new System.Drawing.Point(858, 434);
            this.tbxSvar.Name = "tbxSvar";
            this.tbxSvar.Size = new System.Drawing.Size(533, 41);
            this.tbxSvar.TabIndex = 15;
            this.tbxSvar.TextChanged += new System.EventHandler(this.tbxSvar_TextChanged);
            // 
            // lblScore
            // 
            this.lblScore.AutoSize = true;
            this.lblScore.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScore.Location = new System.Drawing.Point(24, 35);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(118, 36);
            this.lblScore.TabIndex = 21;
            this.lblScore.Text = "Poäng: ";
            // 
            // lblFrågeNummer
            // 
            this.lblFrågeNummer.AutoSize = true;
            this.lblFrågeNummer.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFrågeNummer.Location = new System.Drawing.Point(1549, 35);
            this.lblFrågeNummer.Name = "lblFrågeNummer";
            this.lblFrågeNummer.Size = new System.Drawing.Size(0, 36);
            this.lblFrågeNummer.TabIndex = 22;
            // 
            // FormLevel2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.BurlyWood;
            this.ClientSize = new System.Drawing.Size(1723, 796);
            this.Controls.Add(this.lblFrågeNummer);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.btnNästa);
            this.Controls.Add(this.lblFråga);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbxSvar);
            this.Name = "FormLevel2";
            this.Text = "FormLevel2";
            this.Load += new System.EventHandler(this.FormLevel2_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnNästa;
        private System.Windows.Forms.Label lblFråga;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbxSvar;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblFrågeNummer;
    }
}