namespace IV.Procedimiento_20003669
{
    partial class FormLibros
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
            this.lblNombre    = new System.Windows.Forms.Label();
            this.txtLibro     = new System.Windows.Forms.TextBox();
            this.btnIngresarL = new System.Windows.Forms.Button();
            this.btnLimpiarL  = new System.Windows.Forms.Button();
            this.btnEliminarL = new System.Windows.Forms.Button();
            this.btnVolverL   = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.AutoSize  = false;
            this.lblTitulo.Font      = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location  = new System.Drawing.Point(100, 20);
            this.lblTitulo.Name      = "lblTitulo";
            this.lblTitulo.Size      = new System.Drawing.Size(250, 35);
            this.lblTitulo.TabIndex  = 0;
            this.lblTitulo.Text      = "LIBROS";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblNombre
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(60, 90);
            this.lblNombre.Name     = "lblNombre";
            this.lblNombre.TabIndex = 1;
            this.lblNombre.Text     = "Nombre";

            // txtLibro
            this.txtLibro.Location = new System.Drawing.Point(130, 87);
            this.txtLibro.Name     = "txtLibro";
            this.txtLibro.Size     = new System.Drawing.Size(200, 20);
            this.txtLibro.TabIndex = 2;

            // btnIngresarL
            this.btnIngresarL.Location = new System.Drawing.Point(60, 150);
            this.btnIngresarL.Name     = "btnIngresarL";
            this.btnIngresarL.Size     = new System.Drawing.Size(75, 28);
            this.btnIngresarL.TabIndex = 3;
            this.btnIngresarL.Text     = "Ingresar";
            this.btnIngresarL.UseVisualStyleBackColor = true;
            this.btnIngresarL.Click   += new System.EventHandler(this.btnIngresarL_Click);

            // btnLimpiarL
            this.btnLimpiarL.Location = new System.Drawing.Point(150, 150);
            this.btnLimpiarL.Name     = "btnLimpiarL";
            this.btnLimpiarL.Size     = new System.Drawing.Size(75, 28);
            this.btnLimpiarL.TabIndex = 4;
            this.btnLimpiarL.Text     = "Limpiar";
            this.btnLimpiarL.UseVisualStyleBackColor = true;
            this.btnLimpiarL.Click   += new System.EventHandler(this.btnLimpiarL_Click);

            // btnEliminarL
            this.btnEliminarL.Location = new System.Drawing.Point(240, 150);
            this.btnEliminarL.Name     = "btnEliminarL";
            this.btnEliminarL.Size     = new System.Drawing.Size(75, 28);
            this.btnEliminarL.TabIndex = 5;
            this.btnEliminarL.Text     = "Eliminar";
            this.btnEliminarL.UseVisualStyleBackColor = true;
            this.btnEliminarL.Click   += new System.EventHandler(this.btnEliminarL_Click);

            // btnVolverL
            this.btnVolverL.Location = new System.Drawing.Point(330, 150);
            this.btnVolverL.Name     = "btnVolverL";
            this.btnVolverL.Size     = new System.Drawing.Size(75, 28);
            this.btnVolverL.TabIndex = 6;
            this.btnVolverL.Text     = "Volver";
            this.btnVolverL.UseVisualStyleBackColor = true;
            this.btnVolverL.Click   += new System.EventHandler(this.btnVolverL_Click);

            // FormLibros
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(450, 220);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.txtLibro);
            this.Controls.Add(this.btnIngresarL);
            this.Controls.Add(this.btnLimpiarL);
            this.Controls.Add(this.btnEliminarL);
            this.Controls.Add(this.btnVolverL);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.Name            = "FormLibros";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text            = "Libros";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label  lblTitulo;
        private System.Windows.Forms.Label  lblNombre;
        private System.Windows.Forms.TextBox txtLibro;
        private System.Windows.Forms.Button btnIngresarL;
        private System.Windows.Forms.Button btnLimpiarL;
        private System.Windows.Forms.Button btnEliminarL;
        private System.Windows.Forms.Button btnVolverL;
    }
}
