using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace IV.Procedimiento_20003669
{
    public partial class FormClientes : Form
    {
        // Variables (paso 17 del PDF)
        private SqlConnection conn;
        private SqlCommand    insert1;
        private string        sCn;

        public FormClientes()
        {
            InitializeComponent();

            // Objeto de conexión
            conexion cn = new conexion();
            // Acceso a la función conec de la clase conexion
            cn.conec();
            // Variable para la cadena de conexión
            sCn  = cn.cadena;
            // Conexión
            conn = new SqlConnection(sCn);
        }

        // ── Botón Ingresar (paso 18) ──────────────────────────────────────────
        private void btnIngresarC_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                // Variable insertar
                string insertCliente;
                insertCliente  = "INSERT INTO CLIENTES(NombreCliente)";
                insertCliente += " VALUES (@nombreCliente)";
                insert1 = new SqlCommand(insertCliente, conn);
                insert1.Parameters.Add(new SqlParameter("@nombreCliente", System.Data.SqlDbType.VarChar));
                insert1.Parameters["@nombreCliente"].Value = txtCliente.Text;
                insert1.ExecuteNonQuery();
                txtCliente.Clear();
                MessageBox.Show("Registro ingresado...", "Ingresar",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                conn.Close();
            }
            catch
            {
                MessageBox.Show("El registro no fue ingresado...",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Botón Limpiar (paso 19) ───────────────────────────────────────────
        private void btnLimpiarC_Click(object sender, EventArgs e)
        {
            txtCliente.Clear();
        }

        // ── Botón Volver (paso 20) ────────────────────────────────────────────
        private void btnVolverC_Click(object sender, EventArgs e)
        {
            FormMenu formu1 = new FormMenu();
            formu1.Show();
            this.Hide();
        }

        // ── Botón Eliminar (VI. Análisis de resultados) ───────────────────────
        // CAMBIO PROPIO: agregado según el punto VI del PDF
        // "Configure el botón eliminar que se pueda realizar el mantenimiento en todos los formularios"
        private void btnEliminarC_Click(object sender, EventArgs e)
        {
            if (txtCliente.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese el nombre del cliente a eliminar.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult res = MessageBox.Show(
                "¿Desea eliminar el cliente: " + txtCliente.Text + "?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res != DialogResult.Yes) return;

            try
            {
                conn.Open();
                string sql = "DELETE FROM CLIENTES WHERE NombreCliente = @nombre";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.Add(new SqlParameter("@nombre", System.Data.SqlDbType.VarChar));
                cmd.Parameters["@nombre"].Value = txtCliente.Text.Trim();
                int filas = cmd.ExecuteNonQuery();
                conn.Close();
                if (filas > 0)
                    MessageBox.Show("Registro eliminado...", "Eliminar",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("No se encontró el cliente.", "Eliminar",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCliente.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al eliminar",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
