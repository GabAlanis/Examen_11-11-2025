using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Examen_11_11_2025
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void agregarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Agregar varios = new Agregar();
            varios.Show();
        }

        private void reporteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CrystalReport repo = new CrystalReport();
            repo.Show();
        }
    }
}
