namespace SimuladorDeMedia.formularios
{
    partial class FormVerificarMedia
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
            this.novobtn = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.respostalbl = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.nota2txt = new System.Windows.Forms.TextBox();
            this.nota1txt = new System.Windows.Forms.TextBox();
            this.nometxt = new System.Windows.Forms.TextBox();
            this.calcularbtn = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // novobtn
            // 
            this.novobtn.Location = new System.Drawing.Point(203, 245);
            this.novobtn.Name = "novobtn";
            this.novobtn.Size = new System.Drawing.Size(75, 23);
            this.novobtn.TabIndex = 27;
            this.novobtn.Text = "novo";
            this.novobtn.UseVisualStyleBackColor = true;
            this.novobtn.Click += new System.EventHandler(this.novobtn_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(76, 330);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 13);
            this.label4.TabIndex = 26;
            this.label4.Text = "resposta ->";
            // 
            // respostalbl
            // 
            this.respostalbl.AutoSize = true;
            this.respostalbl.Location = new System.Drawing.Point(147, 330);
            this.respostalbl.Name = "respostalbl";
            this.respostalbl.Size = new System.Drawing.Size(0, 13);
            this.respostalbl.TabIndex = 25;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(76, 150);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(136, 13);
            this.label3.TabIndex = 24;
            this.label3.Text = "digite a nota do exame final";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(76, 94);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(114, 13);
            this.label2.TabIndex = 23;
            this.label2.Text = "digite a sua media final";
            // 
            // nota2txt
            // 
            this.nota2txt.Location = new System.Drawing.Point(79, 166);
            this.nota2txt.Name = "nota2txt";
            this.nota2txt.Size = new System.Drawing.Size(100, 20);
            this.nota2txt.TabIndex = 22;
            // 
            // nota1txt
            // 
            this.nota1txt.Location = new System.Drawing.Point(79, 110);
            this.nota1txt.Name = "nota1txt";
            this.nota1txt.Size = new System.Drawing.Size(100, 20);
            this.nota1txt.TabIndex = 21;
            // 
            // nometxt
            // 
            this.nometxt.Location = new System.Drawing.Point(79, 59);
            this.nometxt.Name = "nometxt";
            this.nometxt.Size = new System.Drawing.Size(100, 20);
            this.nometxt.TabIndex = 20;
            // 
            // calcularbtn
            // 
            this.calcularbtn.Location = new System.Drawing.Point(79, 245);
            this.calcularbtn.Name = "calcularbtn";
            this.calcularbtn.Size = new System.Drawing.Size(75, 23);
            this.calcularbtn.TabIndex = 19;
            this.calcularbtn.Text = "calcular média";
            this.calcularbtn.UseVisualStyleBackColor = true;
            this.calcularbtn.Click += new System.EventHandler(this.calcularbtn_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(76, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 13);
            this.label1.TabIndex = 18;
            this.label1.Text = "digite seu nome";
            // 
            // FormVerificarMedia
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.novobtn);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.respostalbl);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.nota2txt);
            this.Controls.Add(this.nota1txt);
            this.Controls.Add(this.nometxt);
            this.Controls.Add(this.calcularbtn);
            this.Controls.Add(this.label1);
            this.Name = "FormVerificarMedia";
            this.Text = "FormVerificarMedia";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button novobtn;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label respostalbl;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox nota2txt;
        private System.Windows.Forms.TextBox nota1txt;
        private System.Windows.Forms.TextBox nometxt;
        private System.Windows.Forms.Button calcularbtn;
        private System.Windows.Forms.Label label1;
    }
}