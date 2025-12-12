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
    public partial class Agregar : Form
    {
        int id = -1;
        Datos datos = new Datos();
        private void mostrarDatos()
        {
            DataSet ds = datos.getAlldata("select * from alumnos order by id");
            if (ds != null)
            {
                dgvDatos.DataSource = ds.Tables[0];
            }
            else
            {
                MessageBox.Show("Error al cargar los datos", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public Agregar()
        {
            InitializeComponent();
        }

        private void CargarDatos(int id)
        {
            DataSet ds = datos.getAlldata("SELECT * FROM alumnos WHERE id = " + id);
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                textControl.Text = ds.Tables[0].Rows[0]["Control"].ToString();
                textNombre.Text = ds.Tables[0].Rows[0]["Nombre"].ToString();
                textApPaterno.Text = ds.Tables[0].Rows[0]["A_Paterno"].ToString();
                textApMaterno.Text = ds.Tables[0].Rows[0]["A_Materno"].ToString();
                comboCarreras.Text = ds.Tables[0].Rows[0]["Carrera"].ToString();

            }
            else
            {
                MessageBox.Show("No se encontró el cliente", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Agregar_Load(object sender, EventArgs e)
        {

        }

        private void ButAgregar_Click(object sender, EventArgs e)
        {
            bool resultado;
            Datos data = new Datos();

            if (id == -1)
            {
                string query = "INSERT INTO alumnos (Control, Nombre, A_Paterno, A_Materno, Carrera) " + 
                    "VALUES ('" + textControl.Text + "', '" + textNombre.Text + "', '" + textApPaterno.Text + "', " +
                    "'" + textApMaterno.Text + "', '" + comboCarreras.Text + "')";


                resultado = data.ExecuteQuery(query);
                if (resultado)
                {
                    MessageBox.Show("Registro agregado", "Sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Error al agregar el registro", "Sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                string query = "UPDATE alumnos SET " +
                    "Control = '" + textControl.Text + "', " +
                    "Nombre = '" + textNombre.Text + "', " +
                    "A_Paterno = '" + textApPaterno.Text + "', " +
                    "A_Materno = '" + textApMaterno.Text + "', " +
                    "Carrera = '" + comboCarreras.Text + "' " +
                    "WHERE id = " + id;
                resultado = data.ExecuteQuery(query);
                if (resultado)
                {
                    MessageBox.Show("Registro Acutalizdo", "Sistemas", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Error al Actualizar el registro", "Sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txtBuscar_TextChanged_1(object sender, EventArgs e)
        {
            DataSet ds = datos.getAlldata("select * from alumnos where " +
            "Control ilike '%" + txtBuscar.Text + "%' or " +
            "Nombre ilike '%" + txtBuscar.Text + "%' or " +
            "A_Paterno ilike '%" + txtBuscar.Text + "%' or " +
            "A_Materno ilike '%" + txtBuscar.Text + "%' or " +
            "Carrera ilike '%" + comboCarreras.Text + "%'");

            if (ds != null)
            {
                dgvDatos.DataSource = ds.Tables[0];
            }
            else
            {
                MessageBox.Show("Error al cargar los datos", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void editarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvDatos.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvDatos[0, dgvDatos.CurrentCell.RowIndex].Value);
                CargarDatos(id);
                tabControl1.SelectedTab = tabPage1;
                ButAgregar.Text = "Actualizar";
                this.id = id;
            }
        }

        private void eliminarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string id = dgvDatos[0, dgvDatos.CurrentCell.RowIndex].Value.ToString();
            bool resultado;
            Datos datos = new Datos();
            if (MessageBox.Show("¿estas seguro de Borrar?", "Sistema", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                string query = "Delete from alumnos where id = " + id;
                resultado = datos.ExecuteQuery(query);
                if (resultado)
                {
                    MessageBox.Show("Registro Eliminado", "Sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Error al eliminar", "Sistema",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                return;
            }
        }

        private void Agregar_Activated(object sender, EventArgs e)
        {
            mostrarDatos();
        }
    }
}
