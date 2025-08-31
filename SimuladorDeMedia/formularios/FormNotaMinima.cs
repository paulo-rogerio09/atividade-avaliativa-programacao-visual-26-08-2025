using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimuladorDeMedia.formularios
{
    public partial class FormNotaMinima : Form
    {
        public FormNotaMinima()
        {
            InitializeComponent();
        }

        private void calcularbtn_Click(object sender, EventArgs e)
        {
            string nome = Convert.ToString(nometxt.Text);
            double nota1 = Convert.ToDouble(nota1txt.Text);
            double resultado = (500 - 6 * nota1) / 4;
            notalbl.Text = $"{nome}, voce precisa de {resultado} para passar no exame";
        }

        private void FormNotaMinima_Load(object sender, EventArgs e)
        {

        }

        private void novobtn_Click(object sender, EventArgs e)
        {
            nometxt.Clear(); nota1txt.Clear(); notalbl.Text = "";
            nometxt.Select();
        }
    }
}
