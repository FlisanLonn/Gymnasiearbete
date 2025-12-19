namespace GymnasieArbete
{
    partial class FormLevel3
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
            this.lblScore3 = new System.Windows.Forms.Label();
            this.lblFrågeNummer = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnNästa
            // 
            this.btnNästa.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNästa.Location = new System.Drawing.Point(1308, 596);
            this.btnNästa.Name = "btnNästa";
            this.btnNästa.Size = new System.Drawing.Size(152, 71);
            this.btnNästa.TabIndex = 26;
            this.btnNästa.Text = "Nästa";
            this.btnNästa.UseVisualStyleBackColor = true;
            this.btnNästa.Click += new System.EventHandler(this.btnNästa_Click);
            // 
            // lblFråga
            // 
            this.lblFråga.AutoSize = true;
            this.lblFråga.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFråga.Location = new System.Drawing.Point(658, 337);
            this.lblFråga.Name = "lblFråga";
            this.lblFråga.Size = new System.Drawing.Size(1623, 42);
            this.lblFråga.TabIndex = 23;
            this.lblFråga.Text = "Vilken tangent trycker du på i en webbläsare för att öppna utvecklarverktygen (De" +
    "veloper Tools)?";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(849, 480);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(131, 36);
            this.label1.TabIndex = 22;
            this.label1.Text = "Ditt svar:";
            // 
            // tbxSvar
            // 
            this.tbxSvar.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbxSvar.Location = new System.Drawing.Point(986, 480);
            this.tbxSvar.Name = "tbxSvar";
            this.tbxSvar.Size = new System.Drawing.Size(474, 41);
            this.tbxSvar.TabIndex = 21;
            // 
            // lblScore
            // 
            this.lblScore.AutoSize = true;
            this.lblScore.Location = new System.Drawing.Point(31, 26);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(0, 16);
            this.lblScore.TabIndex = 27;
            // 
            // lblScore3
            // 
            this.lblScore3.AutoSize = true;
            this.lblScore3.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScore3.Location = new System.Drawing.Point(28, 26);
            this.lblScore3.Name = "lblScore3";
            this.lblScore3.Size = new System.Drawing.Size(118, 36);
            this.lblScore3.TabIndex = 28;
            this.lblScore3.Text = "Poäng: ";
            // 
            // lblFrågeNummer
            // 
            this.lblFrågeNummer.AutoSize = true;
            this.lblFrågeNummer.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFrågeNummer.Location = new System.Drawing.Point(1606, 26);
            this.lblFrågeNummer.Name = "lblFrågeNummer";
            this.lblFrågeNummer.Size = new System.Drawing.Size(0, 36);
            this.lblFrågeNummer.TabIndex = 29;
            // 
            // FormLevel3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.BurlyWood;
            this.ClientSize = new System.Drawing.Size(1871, 815);
            this.Controls.Add(this.lblFrågeNummer);
            this.Controls.Add(this.lblScore3);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.btnNästa);
            this.Controls.Add(this.lblFråga);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbxSvar);
            this.Name = "FormLevel3";
            this.Text = "FormLevel3";
            this.Load += new System.EventHandler(this.FormLevel3_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnNästa;
        private System.Windows.Forms.Label lblFråga;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbxSvar;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblScore3;
        private System.Windows.Forms.Label lblFrågeNummer;
    }
}