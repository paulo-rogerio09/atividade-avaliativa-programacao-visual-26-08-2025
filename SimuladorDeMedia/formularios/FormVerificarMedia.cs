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
    public partial class FormVerificarMedia : Form
    {
        public FormVerificarMedia()
        {
            InitializeComponent();
        }

        private void calcularbtn_Click(object sender, EventArgs e)
        {
            string nome = Convert.ToString(nometxt.Text);
            double nota1 = Convert.ToDouble(nota1txt.Text);
            double nota2 = Convert.ToDouble(nota2txt.Text);
            double resultado = (6 * nota1 + 4 * nota2) / 10;
            if (resultado >= 50)
            {
                respostalbl.Text = $"parabens {nome}, voce passou com {resultado} de media";
            }
            else
            {
                respostalbl.Text = $"{nome}, voce não passou e ficou com {resultado} de media";

            }
        }

        private void novobtn_Click(object sender, EventArgs e)
        {
            nometxt.Clear(); nota1txt.Clear(); nota2txt.Clear(); respostalbl.Text = "";
            nometxt.Select();
        }
    }
}
