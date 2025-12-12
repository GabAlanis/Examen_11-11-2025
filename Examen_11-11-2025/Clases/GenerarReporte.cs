using CrystalDecisions.CrystalReports.Engine;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen_11_11_2025.Clases
{
    public class GenerarReporte
    {
        string connectionString = "Host=localhost;Username=admin;Password=Santos01;" + "Database=Alumnos";
        public ReportDocument CrearReporte()
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                try
                {
                    string Query = "Select control,nombre,a_paterno, a_materno, carrera from alumnos";

                    NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(Query, connection);

                    DataSetApp ds = new DataSetApp();
                    dataAdapter.Fill(ds, "Alumnos");

                    ReportDocument reporte = new ReportDocument();

                    reporte.Load(@"C:\Users\Gabriel Alanis\source\repos\Examen_11-11-2025\Examen_11-11-2025\CrystalReport1.rpt");
                    reporte.SetDataSource(ds.Tables["Alumnos"]);
                    return reporte;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al generar el reporte: " + ex.Message);
                }
            }

        }
    }
}
