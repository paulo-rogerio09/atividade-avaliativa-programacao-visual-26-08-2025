using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SimuladorDeMedia.formularios;

namespace SimuladorDeMedia
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }



        private void simularMediabnt_Click(object sender, EventArgs e)
        {
            FormSimularMedia form = new FormSimularMedia();
            form.ShowDialog();
        }

        private void notaMinimabtn_Click(object sender, EventArgs e)
        {
            FormNotaMinima form = new FormNotaMinima();
            form.ShowDialog();
        }

        private void verificarMediabtn_Click(object sender, EventArgs e)
        {
            FormVerificarMedia form = new FormVerificarMedia();
            form.ShowDialog();
        }
    }
}
