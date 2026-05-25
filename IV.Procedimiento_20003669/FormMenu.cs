using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace IV.Procedimiento_20003669
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
        }

        // ── Botón Generar: crea BD_Avanzada + tablas desde C# ─────────────────
        private void btnGenerar_Click(object sender, EventArgs e)
        {
            // Conexión a master con autenticación Windows (localdb)
            SqlConnection cnn = new SqlConnection(
                @"server=(localdb)\MSSQLLocalDB;database=master;integrated security=true;TrustServerCertificate=True");

            string crearDB = "CREATE DATABASE BD_Avanzada";

            // Tabla CLIENTES
            string tClientes =
                "USE BD_Avanzada;" +
                "CREATE TABLE CLIENTES(" +
                "id_Cliente int IDENTITY(1,1)," +
                "NombreCliente varchar(100)," +
                "CONSTRAINT PK_cliente PRIMARY KEY(id_Cliente));";

            // Tabla LIBROS  ← CAMBIO PROPIO: agregada según enunciado (Figura 1)
            string tLibros =
                "USE BD_Avanzada;" +
                "CREATE TABLE LIBROS(" +
                "id_Libro int IDENTITY(1,1)," +
                "NombreLibro varchar(150)," +
                "CONSTRAINT PK_libro PRIMARY KEY(id_Libro));";

            // Tabla PEDIDOS
            string tPedidos =
                "USE BD_Avanzada;" +
                "CREATE TABLE PEDIDOS(" +
                "id_Pedido int IDENTITY(1,1)," +
                "id_Cliente int not null," +
                "id_Libro int null," +
                "CantidadPedido int," +
                "FechaPedido varchar(70)," +
                "CONSTRAINT PK_pedido PRIMARY KEY(id_Pedido)," +
                "CONSTRAINT FK_Cliente FOREIGN KEY(id_Cliente) REFERENCES CLIENTES(id_Cliente)," +
                "CONSTRAINT FK_Libro   FOREIGN KEY(id_Libro)   REFERENCES LIBROS(id_Libro));";

            SqlCommand cmd  = new SqlCommand(crearDB,   cnn);
            SqlCommand cmd1 = new SqlCommand(tClientes, cnn);
            SqlCommand cmd2 = new SqlCommand(tLibros,   cnn);
            SqlCommand cmd3 = new SqlCommand(tPedidos,  cnn);

            try
            {
                cnn.Open();
                cmd.ExecuteNonQuery();
                cmd1.ExecuteNonQuery();
                cmd2.ExecuteNonQuery();
                cmd3.ExecuteNonQuery();
                cnn.Close();
                MessageBox.Show("Base de datos" +
                    "\nCreada correctamente...", "Generar",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                    "Error al crear la Base de Datos",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Botón Clientes ────────────────────────────────────────────────────
        private void btnClientes_Click(object sender, EventArgs e)
        {
            FormClientes formu1 = new FormClientes();
            formu1.Show();
            this.Hide();
        }

        // ── Botón Pedidos ─────────────────────────────────────────────────────
        private void btnPedidos_Click(object sender, EventArgs e)
        {
            FormPedidos formu1 = new FormPedidos();
            formu1.Show();
            this.Hide();
        }

        // ── Botón Libros (V. Ejercicio Complementario) ────────────────────────
        private void btnLibros_Click(object sender, EventArgs e)
        {
            FormLibros formu1 = new FormLibros();
            formu1.Show();
            this.Hide();
        }
    }
}
