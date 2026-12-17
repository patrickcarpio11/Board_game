namespace Board_game
{
    partial class FormGioco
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
            this.lbl_risultato = new System.Windows.Forms.Label();
            this.btn_lancio1 = new System.Windows.Forms.Button();
            this.pct_dado2 = new System.Windows.Forms.PictureBox();
            this.pct_dado = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pct_dado2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_dado)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_risultato
            // 
            this.lbl_risultato.AutoSize = true;
            this.lbl_risultato.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_risultato.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.lbl_risultato.Location = new System.Drawing.Point(14, 118);
            this.lbl_risultato.Name = "lbl_risultato";
            this.lbl_risultato.Size = new System.Drawing.Size(105, 20);
            this.lbl_risultato.TabIndex = 11;
            this.lbl_risultato.Text = "Risultato";
            // 
            // btn_lancio1
            // 
            this.btn_lancio1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_lancio1.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_lancio1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btn_lancio1.Location = new System.Drawing.Point(12, 158);
            this.btn_lancio1.Name = "btn_lancio1";
            this.btn_lancio1.Size = new System.Drawing.Size(172, 55);
            this.btn_lancio1.TabIndex = 10;
            this.btn_lancio1.Text = "Lancio dado";
            this.btn_lancio1.UseVisualStyleBackColor = false;
            this.btn_lancio1.Click += new System.EventHandler(this.btn_lancio1_Click);
            // 
            // pct_dado2
            // 
            this.pct_dado2.Image = global::Board_game.Properties.Resources.dice2;
            this.pct_dado2.Location = new System.Drawing.Point(101, 12);
            this.pct_dado2.Name = "pct_dado2";
            this.pct_dado2.Size = new System.Drawing.Size(83, 77);
            this.pct_dado2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pct_dado2.TabIndex = 9;
            this.pct_dado2.TabStop = false;
            // 
            // pct_dado
            // 
            this.pct_dado.Image = global::Board_game.Properties.Resources.dice6;
            this.pct_dado.Location = new System.Drawing.Point(12, 12);
            this.pct_dado.Name = "pct_dado";
            this.pct_dado.Size = new System.Drawing.Size(83, 77);
            this.pct_dado.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pct_dado.TabIndex = 8;
            this.pct_dado.TabStop = false;
            // 
            // FormGioco
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ClientSize = new System.Drawing.Size(1095, 559);
            this.Controls.Add(this.lbl_risultato);
            this.Controls.Add(this.btn_lancio1);
            this.Controls.Add(this.pct_dado2);
            this.Controls.Add(this.pct_dado);
            this.Name = "FormGioco";
            this.Text = "FormGioco";
            ((System.ComponentModel.ISupportInitialize)(this.pct_dado2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_dado)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lbl_risultato;
        private System.Windows.Forms.Button btn_lancio1;
        private System.Windows.Forms.PictureBox pct_dado2;
        private System.Windows.Forms.PictureBox pct_dado;
    }
}