using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace IV.Procedimiento_20003669
{
    public partial class FormPedidos : Form
    {
        // Variables (paso 23)
        private SqlConnection  conn;
        private SqlCommand     insert1;
        private string         sCn;
        private SqlDataAdapter da1;
        private SqlDataReader  dr1;

        public FormPedidos()
        {
            InitializeComponent();

            // Objeto de conexión
            conexion cn = new conexion();
            cn.conec();
            sCn  = cn.cadena;
            conn = new SqlConnection(sCn);
        }

        // ── llenar(): carga cbCliente con id_Cliente (paso 23 + 24) ──────────
        public void llenar()
        {
            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT id_Cliente FROM CLIENTES", conn);
            da.Fill(ds, "CLIENTES");
            cbCliente.DataSource  = ds.Tables[0].DefaultView;
            cbCliente.ValueMember = "id_Cliente";
        }

        // ── Form Load: llama a llenar() (paso 24) ────────────────────────────
        private void FormPedidos_Load(object sender, EventArgs e)
        {
            llenar();
        }

        // ── SelectedIndexChanged de cbCliente (paso 25) ───────────────────────
        private void cbCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            int numero;
            if (!Int32.TryParse(this.cbCliente.Text, out numero))
            {
                // no es número, no hacer nada
            }
            else
            {
                try
                {
                    conn.Open();
                    int num1 = int.Parse(cbCliente.Text);
                    string seleccion;
                    seleccion = "SELECT * FROM CLIENTES WHERE Id_Cliente = " + num1;
                    da1 = new SqlDataAdapter(seleccion, conn);
                    SqlParameter prm = new SqlParameter("Id_Cliente", SqlDbType.Int);
                    prm.Value = num1;
                    da1.SelectCommand.Parameters.Add(prm);
                    dr1 = da1.SelectCommand.ExecuteReader();
                    while (dr1.Read())
                    {
                        lbNombreC.Visible = true;
                        lbNombreC.Text    = dr1["NombreCliente"].ToString().Trim();
                    }
                    conn.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex + "");
                }
                if (dr1 != null)
                {
                    dr1.Close();
                }
            }
        }

        // ── Botón Ingresar (paso 26) ──────────────────────────────────────────
        private void btnIngresarP_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                string insertPedido;
                insertPedido  = "INSERT INTO PEDIDOS(id_Cliente,CantidadPedido,FechaPedido)";
                insertPedido += " VALUES (@id_Cliente,@CantidadPedido,@FechaPedido)";
                insert1 = new SqlCommand(insertPedido, conn);
                insert1.Parameters.Add(new SqlParameter("@id_Cliente",    SqlDbType.Int));
                insert1.Parameters["@id_Cliente"].Value    = cbCliente.Text;
                insert1.Parameters.Add(new SqlParameter("@CantidadPedido", SqlDbType.Int));
                insert1.Parameters["@CantidadPedido"].Value = nUDcant.Value;
                insert1.Parameters.Add(new SqlParameter("@FechaPedido",   SqlDbType.VarChar, 200));
                insert1.Parameters["@FechaPedido"].Value   = dTimel.Text;
                insert1.ExecuteNonQuery();
                cbCliente.Text  = "";
                nUDcant.Value   = 0;
                dTimel.Text     = "";
                MessageBox.Show("Registro agregado...",
                    "Pedido", MessageBoxButtons.OK, MessageBoxIcon.Information);
                conn.Close();
            }
            catch
            {
                MessageBox.Show("El registro no fue agregado...",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Botón Limpiar (paso 27) ───────────────────────────────────────────
        private void btnLimpiarP_Click(object sender, EventArgs e)
        {
            cbCliente.Text  = "";
            nUDcant.Value   = 0;
            dTimel.Text     = "";
            lbNombreC.Text  = "";
        }

        // ── Botón Volver (paso 28) ────────────────────────────────────────────
        private void btnVolverP_Click(object sender, EventArgs e)
        {
            FormMenu formu1 = new FormMenu();
            formu1.Show();
            this.Hide();
        }

        // ── Botón Eliminar (VI. Análisis de resultados) ───────────────────────
        // CAMBIO PROPIO: agregado según punto VI
        // "Configure el botón eliminar que se pueda realizar el mantenimiento en todos los formularios"
        private void btnEliminarP_Click(object sender, EventArgs e)
        {
            if (cbCliente.Text.Trim() == "")
            {
                MessageBox.Show("Seleccione un id_Cliente para eliminar sus pedidos.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult res = MessageBox.Show(
                "¿Eliminar los pedidos del cliente id: " + cbCliente.Text + "?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res != DialogResult.Yes) return;

            try
            {
                conn.Open();
                string sql = "DELETE FROM PEDIDOS WHERE id_Cliente = @id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.Add(new SqlParameter("@id", SqlDbType.Int));
                cmd.Parameters["@id"].Value = int.Parse(cbCliente.Text);
                int filas = cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show(filas + " pedido(s) eliminado(s).", "Eliminar",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                cbCliente.Text = "";
                lbNombreC.Text = "";
                nUDcant.Value  = 0;
                dTimel.Text    = "";
                llenar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al eliminar",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
