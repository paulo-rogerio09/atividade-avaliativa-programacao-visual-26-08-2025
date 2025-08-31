namespace SimuladorDeMedia.formularios
{
    partial class FormNotaMinima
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
            this.label1 = new System.Windows.Forms.Label();
            this.calcularbtn = new System.Windows.Forms.Button();
            this.nometxt = new System.Windows.Forms.TextBox();
            this.nota1txt = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.notalbl = new System.Windows.Forms.Label();
            this.novobtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(114, 93);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "digite seu nome";
            // 
            // calcularbtn
            // 
            this.calcularbtn.Location = new System.Drawing.Point(117, 227);
            this.calcularbtn.Name = "calcularbtn";
            this.calcularbtn.Size = new System.Drawing.Size(75, 23);
            this.calcularbtn.TabIndex = 1;
            this.calcularbtn.Text = "calcular média";
            this.calcularbtn.UseVisualStyleBackColor = true;
            this.calcularbtn.Click += new System.EventHandler(this.calcularbtn_Click);
            // 
            // nometxt
            // 
            this.nometxt.Location = new System.Drawing.Point(117, 119);
            this.nometxt.Name = "nometxt";
            this.nometxt.Size = new System.Drawing.Size(100, 20);
            this.nometxt.TabIndex = 2;
            // 
            // nota1txt
            // 
            this.nota1txt.Location = new System.Drawing.Point(117, 170);
            this.nota1txt.Name = "nota1txt";
            this.nota1txt.Size = new System.Drawing.Size(100, 20);
            this.nota1txt.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(114, 154);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(114, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "digite a sua media final\r\n";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(133, 340);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 13);
            this.label4.TabIndex = 18;
            this.label4.Text = "resposta ->";
            // 
            // notalbl
            // 
            this.notalbl.AutoSize = true;
            this.notalbl.Location = new System.Drawing.Point(204, 340);
            this.notalbl.Name = "notalbl";
            this.notalbl.Size = new System.Drawing.Size(0, 13);
            this.notalbl.TabIndex = 17;
            // 
            // novobtn
            // 
            this.novobtn.Location = new System.Drawing.Point(259, 227);
            this.novobtn.Name = "novobtn";
            this.novobtn.Size = new System.Drawing.Size(75, 23);
            this.novobtn.TabIndex = 19;
            this.novobtn.Text = "novo";
            this.novobtn.UseVisualStyleBackColor = true;
            this.novobtn.Click += new System.EventHandler(this.novobtn_Click);
            // 
            // FormNotaMinima
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.novobtn);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.notalbl);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.nota1txt);
            this.Controls.Add(this.nometxt);
            this.Controls.Add(this.calcularbtn);
            this.Controls.Add(this.label1);
            this.Name = "FormNotaMinima";
            this.Text = "FormNotaMinima";
            this.Load += new System.EventHandler(this.FormNotaMinima_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button calcularbtn;
        private System.Windows.Forms.TextBox nometxt;
        private System.Windows.Forms.TextBox nota1txt;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label notalbl;
        private System.Windows.Forms.Button novobtn;
    }
}