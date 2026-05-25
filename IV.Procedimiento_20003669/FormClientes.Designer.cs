namespace IV.Procedimiento_20003669
{
    partial class FormClientes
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
            this.lblTitulo   = new System.Windows.Forms.Label();
            this.lblNombre   = new System.Windows.Forms.Label();
            this.txtCliente  = new System.Windows.Forms.TextBox();
            this.btnIngresarC = new System.Windows.Forms.Button();
            this.btnLimpiarC  = new System.Windows.Forms.Button();
            this.btnVolverC   = new System.Windows.Forms.Button();
            this.btnEliminarC = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.AutoSize  = false;
            this.lblTitulo.Font      = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location  = new System.Drawing.Point(100, 20);
            this.lblTitulo.Name      = "lblTitulo";
            this.lblTitulo.Size      = new System.Drawing.Size(250, 35);
            this.lblTitulo.TabIndex  = 0;
            this.lblTitulo.Text      = "CLIENTES";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblNombre  — un solo label con la palabra "Nombre" (según enunciado)
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(60, 90);
            this.lblNombre.Name     = "lblNombre";
            this.lblNombre.TabIndex = 1;
            this.lblNombre.Text     = "Nombre";

            // txtCliente  (Name = txtCliente según PDF tabla propiedades Form2)
            this.txtCliente.Location = new System.Drawing.Point(130, 87);
            this.txtCliente.Name     = "txtCliente";
            this.txtCliente.Size     = new System.Drawing.Size(200, 20);
            this.txtCliente.TabIndex = 2;

            // btnIngresarC
            this.btnIngresarC.Location = new System.Drawing.Point(60, 150);
            this.btnIngresarC.Name     = "btnIngresarC";
            this.btnIngresarC.Size     = new System.Drawing.Size(75, 28);
            this.btnIngresarC.TabIndex = 3;
            this.btnIngresarC.Text     = "Ingresar";
            this.btnIngresarC.UseVisualStyleBackColor = true;
            this.btnIngresarC.Click   += new System.EventHandler(this.btnIngresarC_Click);

            // btnLimpiarC
            this.btnLimpiarC.Location = new System.Drawing.Point(150, 150);
            this.btnLimpiarC.Name     = "btnLimpiarC";
            this.btnLimpiarC.Size     = new System.Drawing.Size(75, 28);
            this.btnLimpiarC.TabIndex = 4;
            this.btnLimpiarC.Text     = "Limpiar";
            this.btnLimpiarC.UseVisualStyleBackColor = true;
            this.btnLimpiarC.Click   += new System.EventHandler(this.btnLimpiarC_Click);

            // btnEliminarC  ← VI. Análisis de resultados
            this.btnEliminarC.Location = new System.Drawing.Point(240, 150);
            this.btnEliminarC.Name     = "btnEliminarC";
            this.btnEliminarC.Size     = new System.Drawing.Size(75, 28);
            this.btnEliminarC.TabIndex = 5;
            this.btnEliminarC.Text     = "Eliminar";
            this.btnEliminarC.UseVisualStyleBackColor = true;
            this.btnEliminarC.Click   += new System.EventHandler(this.btnEliminarC_Click);

            // btnVolverC
            this.btnVolverC.Location = new System.Drawing.Point(330, 150);
            this.btnVolverC.Name     = "btnVolverC";
            this.btnVolverC.Size     = new System.Drawing.Size(75, 28);
            this.btnVolverC.TabIndex = 6;
            this.btnVolverC.Text     = "Volver";
            this.btnVolverC.UseVisualStyleBackColor = true;
            this.btnVolverC.Click   += new System.EventHandler(this.btnVolverC_Click);

            // FormClientes
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(450, 220);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.txtCliente);
            this.Controls.Add(this.btnIngresarC);
            this.Controls.Add(this.btnLimpiarC);
            this.Controls.Add(this.btnEliminarC);
            this.Controls.Add(this.btnVolverC);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.Name            = "FormClientes";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text            = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label  lblTitulo;
        private System.Windows.Forms.Label  lblNombre;
        private System.Windows.Forms.TextBox txtCliente;
        private System.Windows.Forms.Button btnIngresarC;
        private System.Windows.Forms.Button btnLimpiarC;
        private System.Windows.Forms.Button btnVolverC;
        private System.Windows.Forms.Button btnEliminarC;
    }
}
