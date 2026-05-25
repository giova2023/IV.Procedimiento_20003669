namespace IV.Procedimiento_20003669
{
    partial class FormMenu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.lblTitulo1  = new System.Windows.Forms.Label();
            this.lblTitulo2  = new System.Windows.Forms.Label();
            this.btnGenerar  = new System.Windows.Forms.Button();
            this.btnClientes = new System.Windows.Forms.Button();
            this.btnPedidos  = new System.Windows.Forms.Button();
            this.btnLibros   = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblTitulo1
            this.lblTitulo1.AutoSize  = false;
            this.lblTitulo1.Font      = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo1.Location  = new System.Drawing.Point(50, 30);
            this.lblTitulo1.Name      = "lblTitulo1";
            this.lblTitulo1.Size      = new System.Drawing.Size(330, 30);
            this.lblTitulo1.TabIndex  = 0;
            this.lblTitulo1.Text      = "BASE DE DATOS";
            this.lblTitulo1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblTitulo2
            this.lblTitulo2.AutoSize  = false;
            this.lblTitulo2.Font      = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo2.Location  = new System.Drawing.Point(50, 65);
            this.lblTitulo2.Name      = "lblTitulo2";
            this.lblTitulo2.Size      = new System.Drawing.Size(330, 30);
            this.lblTitulo2.TabIndex  = 1;
            this.lblTitulo2.Text      = "GENERADA EN C#";
            this.lblTitulo2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // btnGenerar
            this.btnGenerar.Location = new System.Drawing.Point(175, 120);
            this.btnGenerar.Name     = "btnGenerar";
            this.btnGenerar.Size     = new System.Drawing.Size(80, 28);
            this.btnGenerar.TabIndex = 2;
            this.btnGenerar.Text     = "Generar";
            this.btnGenerar.UseVisualStyleBackColor = true;
            this.btnGenerar.Click   += new System.EventHandler(this.btnGenerar_Click);

            // btnClientes
            this.btnClientes.Location = new System.Drawing.Point(50, 190);
            this.btnClientes.Name     = "btnClientes";
            this.btnClientes.Size     = new System.Drawing.Size(80, 28);
            this.btnClientes.TabIndex = 3;
            this.btnClientes.Text     = "Clientes";
            this.btnClientes.UseVisualStyleBackColor = true;
            this.btnClientes.Click   += new System.EventHandler(this.btnClientes_Click);

            // btnPedidos
            this.btnPedidos.Location = new System.Drawing.Point(175, 190);
            this.btnPedidos.Name     = "btnPedidos";
            this.btnPedidos.Size     = new System.Drawing.Size(80, 28);
            this.btnPedidos.TabIndex = 4;
            this.btnPedidos.Text     = "Pedidos";
            this.btnPedidos.UseVisualStyleBackColor = true;
            this.btnPedidos.Click   += new System.EventHandler(this.btnPedidos_Click);

            // btnLibros  ← Ejercicio Complementario
            this.btnLibros.Location = new System.Drawing.Point(300, 190);
            this.btnLibros.Name     = "btnLibros";
            this.btnLibros.Size     = new System.Drawing.Size(80, 28);
            this.btnLibros.TabIndex = 5;
            this.btnLibros.Text     = "Libros";
            this.btnLibros.UseVisualStyleBackColor = true;
            this.btnLibros.Click   += new System.EventHandler(this.btnLibros_Click);

            // FormMenu
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(430, 260);
            this.Controls.Add(this.lblTitulo1);
            this.Controls.Add(this.lblTitulo2);
            this.Controls.Add(this.btnGenerar);
            this.Controls.Add(this.btnClientes);
            this.Controls.Add(this.btnPedidos);
            this.Controls.Add(this.btnLibros);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.Name            = "FormMenu";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text            = "Form1";
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Label  lblTitulo1;
        private System.Windows.Forms.Label  lblTitulo2;
        private System.Windows.Forms.Button btnGenerar;
        private System.Windows.Forms.Button btnClientes;
        private System.Windows.Forms.Button btnPedidos;
        private System.Windows.Forms.Button btnLibros;
    }
}
