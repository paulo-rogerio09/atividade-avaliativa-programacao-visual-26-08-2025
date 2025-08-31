namespace SimuladorDeMedia
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.notaMinimabtn = new System.Windows.Forms.Button();
            this.verificarMediabtn = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.simularMediabnt = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // notaMinimabtn
            // 
            this.notaMinimabtn.Location = new System.Drawing.Point(311, 206);
            this.notaMinimabtn.Name = "notaMinimabtn";
            this.notaMinimabtn.Size = new System.Drawing.Size(144, 39);
            this.notaMinimabtn.TabIndex = 1;
            this.notaMinimabtn.Text = "Nota mínima para ser aprovado no Exame";
            this.notaMinimabtn.UseVisualStyleBackColor = true;
            this.notaMinimabtn.Click += new System.EventHandler(this.notaMinimabtn_Click);
            // 
            // verificarMediabtn
            // 
            this.verificarMediabtn.Location = new System.Drawing.Point(304, 264);
            this.verificarMediabtn.Name = "verificarMediabtn";
            this.verificarMediabtn.Size = new System.Drawing.Size(158, 40);
            this.verificarMediabtn.TabIndex = 2;
            this.verificarMediabtn.Text = "Verificar a média final após a nota do Exame Final";
            this.verificarMediabtn.UseVisualStyleBackColor = true;
            this.verificarMediabtn.Click += new System.EventHandler(this.verificarMediabtn_Click);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(776, 23);
            this.label1.TabIndex = 3;
            this.label1.Text = "Simulador de Media";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // simularMediabnt
            // 
            this.simularMediabnt.Location = new System.Drawing.Point(323, 167);
            this.simularMediabnt.Name = "simularMediabnt";
            this.simularMediabnt.Size = new System.Drawing.Size(113, 23);
            this.simularMediabnt.TabIndex = 4;
            this.simularMediabnt.Text = "Simular média";
            this.simularMediabnt.UseVisualStyleBackColor = true;
            this.simularMediabnt.Click += new System.EventHandler(this.simularMediabnt_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.simularMediabnt);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.verificarMediabtn);
            this.Controls.Add(this.notaMinimabtn);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button notaMinimabtn;
        private System.Windows.Forms.Button verificarMediabtn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button simularMediabnt;
    }
}

