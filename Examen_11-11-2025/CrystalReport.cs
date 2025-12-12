using CrystalDecisions.CrystalReports.Engine;
using Examen_11_11_2025.Clases;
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
    public partial class CrystalReport : Form
    {
        public CrystalReport()
        {
            InitializeComponent();
        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {
            GenerarReporte reporte = new GenerarReporte();
            ReportDocument imprime;
            imprime = reporte.CrearReporte();

            crystalReportViewer1.ReportSource = imprime;
            crystalReportViewer1.RefreshReport();
        }
    }
}
