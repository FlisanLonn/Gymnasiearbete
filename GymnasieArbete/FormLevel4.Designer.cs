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
            this.SuspendLayout();
            // 
            // btnFörslag1
            // 
            this.btnFörslag1.Location = new System.Drawing.Point(248, 285);
            this.btnFörslag1.Name = "btnFörslag1";
            this.btnFörslag1.Size = new System.Drawing.Size(197, 67);
            this.btnFörslag1.TabIndex = 0;
            this.btnFörslag1.UseVisualStyleBackColor = true;
            // 
            // btnFörslag2
            // 
            this.btnFörslag2.Location = new System.Drawing.Point(486, 285);
            this.btnFörslag2.Name = "btnFörslag2";
            this.btnFörslag2.Size = new System.Drawing.Size(197, 67);
            this.btnFörslag2.TabIndex = 1;
            this.btnFörslag2.UseVisualStyleBackColor = true;
            // 
            // btnFörslag3
            // 
            this.btnFörslag3.Location = new System.Drawing.Point(717, 285);
            this.btnFörslag3.Name = "btnFörslag3";
            this.btnFörslag3.Size = new System.Drawing.Size(197, 67);
            this.btnFörslag3.TabIndex = 2;
            this.btnFörslag3.UseVisualStyleBackColor = true;

            // 
            // btnFörslag5
            // 
            this.btnFörslag5.Location = new System.Drawing.Point(607, 390);
            this.btnFörslag5.Name = "btnFörslag5";
            this.btnFörslag5.Size = new System.Drawing.Size(197, 67);
            this.btnFörslag5.TabIndex = 3;
            this.btnFörslag5.UseVisualStyleBackColor = true;
            // 
            // btnFörslag4
            // 
            this.btnFörslag4.Location = new System.Drawing.Point(344, 390);
            this.btnFörslag4.Name = "btnFörslag4";
            this.btnFörslag4.Size = new System.Drawing.Size(197, 67);
            this.btnFörslag4.TabIndex = 4;
            this.btnFörslag4.UseVisualStyleBackColor = true;
            // 
            // lblFråga
            // 
            this.lblFråga.AutoSize = true;
            this.lblFråga.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFråga.Location = new System.Drawing.Point(12, 94);
            this.lblFråga.Name = "lblFråga";
            this.lblFråga.Size = new System.Drawing.Size(1264, 32);
            this.lblFråga.TabIndex = 5;
            this.lblFråga.Text = "Vilket kommando skriver man i terminalen för att lista alla filer och mappar i de" +
    "n aktuella katalogen?";
            // 
            // btnNästa
            // 
            this.btnNästa.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNästa.Location = new System.Drawing.Point(985, 390);
            this.btnNästa.Name = "btnNästa";
            this.btnNästa.Size = new System.Drawing.Size(204, 89);
            this.btnNästa.TabIndex = 6;
            this.btnNästa.Text = "Nästa";
            this.btnNästa.UseVisualStyleBackColor = true;
            this.btnNästa.Click += new System.EventHandler(this.btnNästa_Click);
            // 
            // FormLevel4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1354, 541);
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
    }
}