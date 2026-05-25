namespace IV.Procedimiento_20003669
{
    partial class FormPedidos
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
            this.lblTitulo    = new System.Windows.Forms.Label();
            this.lblIdCliente = new System.Windows.Forms.Label();
            this.cbCliente    = new System.Windows.Forms.ComboBox();
            this.lblNombreH   = new System.Windows.Forms.Label();
            this.lbNombreC    = new System.Windows.Forms.Label();
            this.lblCantidad  = new System.Windows.Forms.Label();
            this.nUDcant      = new System.Windows.Forms.NumericUpDown();
            this.lblFecha     = new System.Windows.Forms.Label();
            this.dTimel       = new System.Windows.Forms.DateTimePicker();
            this.btnIngresarP = new System.Windows.Forms.Button();
            this.btnLimpiarP  = new System.Windows.Forms.Button();
            this.btnVolverP   = new System.Windows.Forms.Button();
            this.btnEliminarP = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nUDcant)).BeginInit();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.AutoSize  = false;
            this.lblTitulo.Font      = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location  = new System.Drawing.Point(20, 15);
            this.lblTitulo.Name      = "lblTitulo";
            this.lblTitulo.Size      = new System.Drawing.Size(160, 35);
            this.lblTitulo.TabIndex  = 0;
            this.lblTitulo.Text      = "PEDIDOS";

            // lblIdCliente
            this.lblIdCliente.AutoSize = true;
            this.lblIdCliente.Location = new System.Drawing.Point(20, 70);
            this.lblIdCliente.Name     = "lblIdCliente";
            this.lblIdCliente.TabIndex = 1;
            this.lblIdCliente.Text     = "Id Cliente";

            // cbCliente  (Name = cbCliente según PDF)
            this.cbCliente.FormattingEnabled     = true;
            this.cbCliente.Location              = new System.Drawing.Point(100, 67);
            this.cbCliente.Name                  = "cbCliente";
            this.cbCliente.Size                  = new System.Drawing.Size(180, 21);
            this.cbCliente.TabIndex              = 2;
            this.cbCliente.SelectedIndexChanged += new System.EventHandler(this.cbCliente_SelectedIndexChanged);

            // lblNombreH
            this.lblNombreH.AutoSize = true;
            this.lblNombreH.Location = new System.Drawing.Point(310, 60);
            this.lblNombreH.Name     = "lblNombreH";
            this.lblNombreH.TabIndex = 3;
            this.lblNombreH.Text     = "Nombre:";

            // lbNombreC  (Name = lbNombreC, Visible = false inicialmente, según PDF)
            this.lbNombreC.AutoSize = true;
            this.lbNombreC.Location = new System.Drawing.Point(310, 80);
            this.lbNombreC.Name     = "lbNombreC";
            this.lbNombreC.TabIndex = 4;
            this.lbNombreC.Text     = "label6";
            this.lbNombreC.Visible  = false;

            // lblCantidad
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Location = new System.Drawing.Point(20, 120);
            this.lblCantidad.Name     = "lblCantidad";
            this.lblCantidad.TabIndex = 5;
            this.lblCantidad.Text     = "Cantidad de Libros";

            // nUDcant  (Name = nUDcant según PDF)
            this.nUDcant.Location = new System.Drawing.Point(150, 118);
            this.nUDcant.Maximum  = new decimal(new int[] { 9999, 0, 0, 0 });
            this.nUDcant.Name     = "nUDcant";
            this.nUDcant.Size     = new System.Drawing.Size(60, 20);
            this.nUDcant.TabIndex = 6;

            // lblFecha
            this.lblFecha.AutoSize = true;
            this.lblFecha.Location = new System.Drawing.Point(20, 165);
            this.lblFecha.Name     = "lblFecha";
            this.lblFecha.TabIndex = 7;
            this.lblFecha.Text     = "Fecha";

            // dTimel  (Name = dTimel según PDF)
            this.dTimel.Format   = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dTimel.Location = new System.Drawing.Point(75, 162);
            this.dTimel.Name     = "dTimel";
            this.dTimel.Size     = new System.Drawing.Size(230, 20);
            this.dTimel.TabIndex = 8;

            // btnIngresarP  (Name = btnIngresarP según PDF)
            this.btnIngresarP.Location = new System.Drawing.Point(20, 220);
            this.btnIngresarP.Name     = "btnIngresarP";
            this.btnIngresarP.Size     = new System.Drawing.Size(75, 28);
            this.btnIngresarP.TabIndex = 9;
            this.btnIngresarP.Text     = "Ingresar";
            this.btnIngresarP.UseVisualStyleBackColor = true;
            this.btnIngresarP.Click   += new System.EventHandler(this.btnIngresarP_Click);

            // btnLimpiarP  (Name = btnLimpiarP según PDF)
            this.btnLimpiarP.Location = new System.Drawing.Point(105, 220);
            this.btnLimpiarP.Name     = "btnLimpiarP";
            this.btnLimpiarP.Size     = new System.Drawing.Size(75, 28);
            this.btnLimpiarP.TabIndex = 10;
            this.btnLimpiarP.Text     = "Limpiar";
            this.btnLimpiarP.UseVisualStyleBackColor = true;
            this.btnLimpiarP.Click   += new System.EventHandler(this.btnLimpiarP_Click);

            // btnEliminarP  ← VI. Análisis de resultados
            this.btnEliminarP.Location = new System.Drawing.Point(195, 220);
            this.btnEliminarP.Name     = "btnEliminarP";
            this.btnEliminarP.Size     = new System.Drawing.Size(75, 28);
            this.btnEliminarP.TabIndex = 11;
            this.btnEliminarP.Text     = "Eliminar";
            this.btnEliminarP.UseVisualStyleBackColor = true;
            this.btnEliminarP.Click   += new System.EventHandler(this.btnEliminarP_Click);

            // btnVolverP  (Name = btnVolverP según PDF)
            this.btnVolverP.Location = new System.Drawing.Point(380, 220);
            this.btnVolverP.Name     = "btnVolverP";
            this.btnVolverP.Size     = new System.Drawing.Size(75, 28);
            this.btnVolverP.TabIndex = 12;
            this.btnVolverP.Text     = "Volver";
            this.btnVolverP.UseVisualStyleBackColor = true;
            this.btnVolverP.Click   += new System.EventHandler(this.btnVolverP_Click);

            // FormPedidos
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(480, 280);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblIdCliente);
            this.Controls.Add(this.cbCliente);
            this.Controls.Add(this.lblNombreH);
            this.Controls.Add(this.lbNombreC);
            this.Controls.Add(this.lblCantidad);
            this.Controls.Add(this.nUDcant);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.dTimel);
            this.Controls.Add(this.btnIngresarP);
            this.Controls.Add(this.btnLimpiarP);
            this.Controls.Add(this.btnEliminarP);
            this.Controls.Add(this.btnVolverP);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.Name            = "FormPedidos";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text            = "Form3";
            this.Load           += new System.EventHandler(this.FormPedidos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nUDcant)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label           lblTitulo;
        private System.Windows.Forms.Label           lblIdCliente;
        private System.Windows.Forms.ComboBox        cbCliente;
        private System.Windows.Forms.Label           lblNombreH;
        private System.Windows.Forms.Label           lbNombreC;
        private System.Windows.Forms.Label           lblCantidad;
        private System.Windows.Forms.NumericUpDown   nUDcant;
        private System.Windows.Forms.Label           lblFecha;
        private System.Windows.Forms.DateTimePicker  dTimel;
        private System.Windows.Forms.Button          btnIngresarP;
        private System.Windows.Forms.Button          btnLimpiarP;
        private System.Windows.Forms.Button          btnEliminarP;
        private System.Windows.Forms.Button          btnVolverP;
    }
}
