namespace GymnasieArbete
{
    partial class FormLevel4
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
            this.btnFörslag1 = new System.Windows.Forms.Button();
            this.btnFörslag2 = new System.Windows.Forms.Button();
            this.btnFörslag3 = new System.Windows.Forms.Button();
            this.btnFörslag5 = new System.Windows.Forms.Button();
            this.btnFörslag4 = new System.Windows.Forms.Button();
            this.lblFråga = new System.Windows.Forms.Label();
            this.btnNästa = new System.Windows.Forms.Button();
            this.btnScore = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnFörslag1
            // 
            this.btnFörslag1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFörslag1.Location = new System.Drawing.Point(854, 326);
            this.btnFörslag1.Name = "btnFörslag1";
            this.btnFörslag1.Size = new System.Drawing.Size(351, 130);
            this.btnFörslag1.TabIndex = 0;
            this.btnFörslag1.UseVisualStyleBackColor = true;
            this.btnFörslag1.Click += new System.EventHandler(this.btnFörslag1_Click);
            // 
            // btnFörslag2
            // 
            this.btnFörslag2.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFörslag2.Location = new System.Drawing.Point(1434, 317);
            this.btnFörslag2.Name = "btnFörslag2";
            this.btnFörslag2.Size = new System.Drawing.Size(351, 130);
            this.btnFörslag2.TabIndex = 1;
            this.btnFörslag2.UseVisualStyleBackColor = true;
            // 
            // btnFörslag3
            // 
            this.btnFörslag3.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFörslag3.Location = new System.Drawing.Point(1142, 560);
            this.btnFörslag3.Name = "btnFörslag3";
            this.btnFörslag3.Size = new System.Drawing.Size(351, 130);
            this.btnFörslag3.TabIndex = 2;
            this.btnFörslag3.UseVisualStyleBackColor = true;
            // 
            // btnFörslag5
            // 
            this.btnFörslag5.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFörslag5.Location = new System.Drawing.Point(636, 560);
            this.btnFörslag5.Name = "btnFörslag5";
            this.btnFörslag5.Size = new System.Drawing.Size(351, 130);
            this.btnFörslag5.TabIndex = 3;
            this.btnFörslag5.UseVisualStyleBackColor = true;
            this.btnFörslag5.Click += new System.EventHandler(this.btnFörslag5_Click);
            // 
            // btnFörslag4
            // 
            this.btnFörslag4.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFörslag4.Location = new System.Drawing.Point(321, 317);
            this.btnFörslag4.Name = "btnFörslag4";
            this.btnFörslag4.Size = new System.Drawing.Size(351, 130);
            this.btnFörslag4.TabIndex = 4;
            this.btnFörslag4.UseVisualStyleBackColor = true;
            this.btnFörslag4.Click += new System.EventHandler(this.btnFörslag4_Click);
            // 
            // lblFråga
            // 
            this.lblFråga.AutoSize = true;
            this.lblFråga.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFråga.Location = new System.Drawing.Point(203, 203);
            this.lblFråga.Name = "lblFråga";
            this.lblFråga.Size = new System.Drawing.Size(1654, 42);
            this.lblFråga.TabIndex = 5;
            this.lblFråga.Text = "Vilket kommando skriver man i terminalen för att lista alla filer och mappar i de" +
    "n aktuella katalogen?";
            // 
            // btnNästa
            // 
            this.btnNästa.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNästa.Location = new System.Drawing.Point(1678, 724);
            this.btnNästa.Name = "btnNästa";
            this.btnNästa.Size = new System.Drawing.Size(204, 89);
            this.btnNästa.TabIndex = 6;
            this.btnNästa.Text = "Nästa";
            this.btnNästa.UseVisualStyleBackColor = true;
            this.btnNästa.Click += new System.EventHandler(this.btnNästa_Click);
            // 
            // btnScore
            // 
            this.btnScore.AutoSize = true;
            this.btnScore.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnScore.Location = new System.Drawing.Point(33, 28);
            this.btnScore.Name = "btnScore";
            this.btnScore.Size = new System.Drawing.Size(118, 36);
            this.btnScore.TabIndex = 7;
            this.btnScore.Text = "Poäng: ";
            // 
            // FormLevel4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1869, 806);
            this.Controls.Add(this.btnScore);
            this.Controls.Add(this.btnNästa);
            this.Controls.Add(this.lblFråga);
            this.Controls.Add(this.btnFörslag4);
            this.Controls.Add(this.btnFörslag5);
            this.Controls.Add(this.btnFörslag3);
            this.Controls.Add(this.btnFörslag2);
            this.Controls.Add(this.btnFörslag1);
            this.Name = "FormLevel4";
            this.Text = "FormLevel4";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnFörslag1;
        private System.Windows.Forms.Button btnFörslag2;
        private System.Windows.Forms.Button btnFörslag3;
        private System.Windows.Forms.Button btnFörslag5;
        private System.Windows.Forms.Button btnFörslag4;
        private System.Windows.Forms.Label lblFråga;
        private System.Windows.Forms.Button btnNästa;
        private System.Windows.Forms.Label btnScore;
    }
}