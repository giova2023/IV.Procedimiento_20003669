using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace IV.Procedimiento_20003669
{
    // V. Ejercicio Complementario: "Complete el ejercicio con todas las tablas mostradas en la Figura 1"
    // VI. Análisis: "Realice el formulario que hace falta para la tabla libros"
    //               "Configure el botón eliminar que se pueda realizar el mantenimiento en todos los formularios"
    public partial class FormLibros : Form
    {
        // Variables — mismo patrón que Form2 y Form3 del PDF
        private SqlConnection conn;
        private SqlCommand    insert1;
        private string        sCn;

        public FormLibros()
        {
            InitializeComponent();

            // Objeto de conexión
            conexion cn = new conexion();
            cn.conec();
            sCn  = cn.cadena;
            conn = new SqlConnection(sCn);
        }

        // ── Botón Ingresar ────────────────────────────────────────────────────
        private void btnIngresarL_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                string insertLibro;
                insertLibro  = "INSERT INTO LIBROS(NombreLibro)";
                insertLibro += " VALUES (@nombreLibro)";
                insert1 = new SqlCommand(insertLibro, conn);
                insert1.Parameters.Add(new SqlParameter("@nombreLibro", System.Data.SqlDbType.VarChar));
                insert1.Parameters["@nombreLibro"].Value = txtLibro.Text;
                insert1.ExecuteNonQuery();
                txtLibro.Clear();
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

        // ── Botón Limpiar ─────────────────────────────────────────────────────
        private void btnLimpiarL_Click(object sender, EventArgs e)
        {
            txtLibro.Clear();
        }

        // ── Botón Eliminar (VI. Análisis de resultados) ───────────────────────
        private void btnEliminarL_Click(object sender, EventArgs e)
        {
            if (txtLibro.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese el nombre del libro a eliminar.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult res = MessageBox.Show(
                "¿Desea eliminar el libro: " + txtLibro.Text + "?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res != DialogResult.Yes) return;

            try
            {
                conn.Open();
                string sql = "DELETE FROM LIBROS WHERE NombreLibro = @nombre";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.Add(new SqlParameter("@nombre", System.Data.SqlDbType.VarChar));
                cmd.Parameters["@nombre"].Value = txtLibro.Text.Trim();
                int filas = cmd.ExecuteNonQuery();
                conn.Close();
                if (filas > 0)
                    MessageBox.Show("Registro eliminado...", "Eliminar",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("No se encontró el libro.", "Eliminar",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLibro.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al eliminar",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Botón Volver ──────────────────────────────────────────────────────
        private void btnVolverL_Click(object sender, EventArgs e)
        {
            FormMenu formu1 = new FormMenu();
            formu1.Show();
            this.Hide();
        }
    }
}
