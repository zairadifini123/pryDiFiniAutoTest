namespace pryDiFiniAutoTest
{
    partial class frmAutoTest
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            grpRegistro = new GroupBox();
            lblTitular = new Label();
            txtTitular = new TextBox();
            numAnioFabricacion = new NumericUpDown();
            lblAño = new Label();
            txtDominio = new TextBox();
            lblDominio = new Label();
            txtNroTurno = new TextBox();
            lblTurnos = new Label();
            grpConsultas = new GroupBox();
            txtDominio6Caracteres = new TextBox();
            label2 = new Label();
            txtAnioMasAntiguo = new TextBox();
            lblAñoAntiguo = new Label();
            txtCantidadTurnos = new TextBox();
            lblCantidadTurnos = new Label();
            btnRegistrar = new Button();
            btnSalir = new Button();
            btnConsultar = new Button();
            grpRegistro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numAnioFabricacion).BeginInit();
            grpConsultas.SuspendLayout();
            SuspendLayout();
            // 
            // grpRegistro
            // 
            grpRegistro.Controls.Add(lblTitular);
            grpRegistro.Controls.Add(txtTitular);
            grpRegistro.Controls.Add(numAnioFabricacion);
            grpRegistro.Controls.Add(lblAño);
            grpRegistro.Controls.Add(txtDominio);
            grpRegistro.Controls.Add(lblDominio);
            grpRegistro.Controls.Add(txtNroTurno);
            grpRegistro.Controls.Add(lblTurnos);
            grpRegistro.Location = new Point(12, 12);
            grpRegistro.Name = "grpRegistro";
            grpRegistro.Size = new Size(546, 259);
            grpRegistro.TabIndex = 2;
            grpRegistro.TabStop = false;
            grpRegistro.Text = "Registro de turnos";
            // 
            // lblTitular
            // 
            lblTitular.AutoSize = true;
            lblTitular.Location = new Point(20, 204);
            lblTitular.Name = "lblTitular";
            lblTitular.Size = new Size(51, 20);
            lblTitular.TabIndex = 7;
            lblTitular.Text = "Titular";
            // 
            // txtTitular
            // 
            txtTitular.Location = new Point(155, 201);
            txtTitular.MaxLength = 30;
            txtTitular.Name = "txtTitular";
            txtTitular.Size = new Size(360, 27);
            txtTitular.TabIndex = 6;
            // 
            // numAnioFabricacion
            // 
            numAnioFabricacion.Location = new Point(155, 147);
            numAnioFabricacion.Maximum = new decimal(new int[] { 2021, 0, 0, 0 });
            numAnioFabricacion.Minimum = new decimal(new int[] { 1950, 0, 0, 0 });
            numAnioFabricacion.Name = "numAnioFabricacion";
            numAnioFabricacion.Size = new Size(63, 27);
            numAnioFabricacion.TabIndex = 5;
            numAnioFabricacion.Value = new decimal(new int[] { 1950, 0, 0, 0 });
            // 
            // lblAño
            // 
            lblAño.AutoSize = true;
            lblAño.Location = new Point(20, 149);
            lblAño.Name = "lblAño";
            lblAño.Size = new Size(115, 20);
            lblAño.TabIndex = 4;
            lblAño.Text = "Año Fabricacion";
            // 
            // txtDominio
            // 
            txtDominio.Location = new Point(155, 93);
            txtDominio.MaxLength = 7;
            txtDominio.Name = "txtDominio";
            txtDominio.Size = new Size(125, 27);
            txtDominio.TabIndex = 3;
            txtDominio.KeyPress += txtDominio_KeyPress;
            // 
            // lblDominio
            // 
            lblDominio.AutoSize = true;
            lblDominio.Location = new Point(20, 96);
            lblDominio.Name = "lblDominio";
            lblDominio.Size = new Size(67, 20);
            lblDominio.TabIndex = 2;
            lblDominio.Text = "Dominio";
            // 
            // txtNroTurno
            // 
            txtNroTurno.Location = new Point(155, 47);
            txtNroTurno.MaxLength = 5;
            txtNroTurno.Name = "txtNroTurno";
            txtNroTurno.Size = new Size(81, 27);
            txtNroTurno.TabIndex = 1;
            txtNroTurno.KeyPress += txtNroTurno_KeyPress;
            // 
            // lblTurnos
            // 
            lblTurnos.AutoSize = true;
            lblTurnos.Location = new Point(20, 50);
            lblTurnos.Name = "lblTurnos";
            lblTurnos.Size = new Size(129, 20);
            lblTurnos.TabIndex = 0;
            lblTurnos.Text = "Numero de turnos";
            // 
            // grpConsultas
            // 
            grpConsultas.Controls.Add(txtDominio6Caracteres);
            grpConsultas.Controls.Add(label2);
            grpConsultas.Controls.Add(txtAnioMasAntiguo);
            grpConsultas.Controls.Add(lblAñoAntiguo);
            grpConsultas.Controls.Add(txtCantidadTurnos);
            grpConsultas.Controls.Add(lblCantidadTurnos);
            grpConsultas.Location = new Point(12, 302);
            grpConsultas.Name = "grpConsultas";
            grpConsultas.Size = new Size(546, 202);
            grpConsultas.TabIndex = 8;
            grpConsultas.TabStop = false;
            grpConsultas.Text = "Estadisticas";
            // 
            // txtDominio6Caracteres
            // 
            txtDominio6Caracteres.Location = new Point(287, 146);
            txtDominio6Caracteres.Name = "txtDominio6Caracteres";
            txtDominio6Caracteres.ReadOnly = true;
            txtDominio6Caracteres.Size = new Size(81, 27);
            txtDominio6Caracteres.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 149);
            label2.Name = "label2";
            label2.Size = new Size(261, 20);
            label2.TabIndex = 4;
            label2.Text = "Cantidad con dominio de 6 caracteres";
            // 
            // txtAnioMasAntiguo
            // 
            txtAnioMasAntiguo.Location = new Point(287, 93);
            txtAnioMasAntiguo.Name = "txtAnioMasAntiguo";
            txtAnioMasAntiguo.ReadOnly = true;
            txtAnioMasAntiguo.Size = new Size(81, 27);
            txtAnioMasAntiguo.TabIndex = 3;
            // 
            // lblAñoAntiguo
            // 
            lblAñoAntiguo.AutoSize = true;
            lblAñoAntiguo.Location = new Point(20, 96);
            lblAñoAntiguo.Name = "lblAñoAntiguo";
            lblAñoAntiguo.Size = new Size(122, 20);
            lblAñoAntiguo.TabIndex = 2;
            lblAñoAntiguo.Text = "Año mas antiguo";
            // 
            // txtCantidadTurnos
            // 
            txtCantidadTurnos.Location = new Point(287, 47);
            txtCantidadTurnos.Name = "txtCantidadTurnos";
            txtCantidadTurnos.ReadOnly = true;
            txtCantidadTurnos.Size = new Size(81, 27);
            txtCantidadTurnos.TabIndex = 1;
            // 
            // lblCantidadTurnos
            // 
            lblCantidadTurnos.AutoSize = true;
            lblCantidadTurnos.Location = new Point(20, 50);
            lblCantidadTurnos.Name = "lblCantidadTurnos";
            lblCantidadTurnos.Size = new Size(135, 20);
            lblCantidadTurnos.TabIndex = 0;
            lblCantidadTurnos.Text = "Cantidad de turnos";
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(583, 23);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(108, 46);
            btnRegistrar.TabIndex = 9;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(583, 123);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(108, 46);
            btnSalir.TabIndex = 10;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(583, 313);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(108, 46);
            btnConsultar.TabIndex = 11;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = true;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // frmAutoTest
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(732, 528);
            Controls.Add(btnConsultar);
            Controls.Add(btnSalir);
            Controls.Add(btnRegistrar);
            Controls.Add(grpConsultas);
            Controls.Add(grpRegistro);
            Name = "frmAutoTest";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Auto Test";
            Load += frmAutoTest_Load;
            grpRegistro.ResumeLayout(false);
            grpRegistro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numAnioFabricacion).EndInit();
            grpConsultas.ResumeLayout(false);
            grpConsultas.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpRegistro;
        private Label lblTurnos;
        private TextBox txtNroTurno;
        private TextBox txtDominio;
        private Label lblDominio;
        private Label lblTitular;
        private TextBox txtTitular;
        private NumericUpDown numAnioFabricacion;
        private Label lblAño;
        private GroupBox grpConsultas;
        private TextBox txtDominio6Caracteres;
        private NumericUpDown numericUpDown1;
        private Label label2;
        private TextBox txtAnioMasAntiguo;
        private Label lblAñoAntiguo;
        private TextBox txtCantidadTurnos;
        private Label lblCantidadTurnos;
        private Button btnRegistrar;
        private Button btnSalir;
        private Button btnConsultar;
    }
}
