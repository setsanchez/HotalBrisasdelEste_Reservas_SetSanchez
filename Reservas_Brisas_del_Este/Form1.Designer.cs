namespace Reservas_Brisas_del_Este
{
    partial class frmReservas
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            txtHuesped = new TextBox();
            label2 = new Label();
            txtTelefono = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtHabitacion = new TextBox();
            txtNoches = new TextBox();
            cboTipo = new ComboBox();
            lblImporte = new Label();
            lblItbis = new Label();
            lblTotal = new Label();
            lblReservas = new Label();
            btnRegistrar = new Button();
            btnNuevaReserva = new Button();
            btnSalir = new Button();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 39);
            label1.Name = "label1";
            label1.Size = new Size(68, 20);
            label1.TabIndex = 0;
            label1.Text = "huésped:";
            // 
            // txtHuesped
            // 
            txtHuesped.Location = new Point(86, 36);
            txtHuesped.Name = "txtHuesped";
            txtHuesped.Size = new Size(273, 27);
            txtHuesped.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(406, 39);
            label2.Name = "label2";
            label2.Size = new Size(68, 20);
            label2.TabIndex = 2;
            label2.Text = "teléfono:";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(480, 36);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(182, 27);
            txtTelefono.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(236, 100);
            label3.Name = "label3";
            label3.Size = new Size(42, 20);
            label3.TabIndex = 4;
            label3.Text = "Tipo:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 100);
            label4.Name = "label4";
            label4.Size = new Size(85, 20);
            label4.TabIndex = 5;
            label4.Text = "Habitación:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(480, 100);
            label5.Name = "label5";
            label5.Size = new Size(61, 20);
            label5.TabIndex = 6;
            label5.Text = "Noches:";
            // 
            // txtHabitacion
            // 
            txtHabitacion.Location = new Point(103, 97);
            txtHabitacion.Name = "txtHabitacion";
            txtHabitacion.Size = new Size(92, 27);
            txtHabitacion.TabIndex = 7;
            // 
            // txtNoches
            // 
            txtNoches.Location = new Point(547, 97);
            txtNoches.Name = "txtNoches";
            txtNoches.Size = new Size(69, 27);
            txtNoches.TabIndex = 9;
            // 
            // cboTipo
            // 
            cboTipo.FormattingEnabled = true;
            cboTipo.Items.AddRange(new object[] { "Sencilla", "Doble", "Suite" });
            cboTipo.Location = new Point(284, 97);
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new Size(151, 28);
            cboTipo.TabIndex = 10;
            // 
            // lblImporte
            // 
            lblImporte.AutoSize = true;
            lblImporte.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblImporte.Location = new Point(12, 153);
            lblImporte.Name = "lblImporte";
            lblImporte.Size = new Size(0, 20);
            lblImporte.TabIndex = 12;
            // 
            // lblItbis
            // 
            lblItbis.AutoSize = true;
            lblItbis.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblItbis.Location = new Point(210, 153);
            lblItbis.Name = "lblItbis";
            lblItbis.Size = new Size(0, 20);
            lblItbis.TabIndex = 14;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(396, 153);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(39, 20);
            lblTotal.TabIndex = 16;
            // 
            // lblReservas
            // 
            lblReservas.AutoSize = true;
            lblReservas.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblReservas.Location = new Point(12, 202);
            lblReservas.Name = "lblReservas";
            lblReservas.Size = new Size(0, 20);
            lblReservas.TabIndex = 17;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(12, 237);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(123, 34);
            btnRegistrar.TabIndex = 20;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnNuevaReserva
            // 
            btnNuevaReserva.Location = new Point(151, 237);
            btnNuevaReserva.Name = "btnNuevaReserva";
            btnNuevaReserva.Size = new Size(123, 34);
            btnNuevaReserva.TabIndex = 21;
            btnNuevaReserva.Text = "Nueva reserva";
            btnNuevaReserva.UseVisualStyleBackColor = true;
            btnNuevaReserva.Click += btnNuevaReserva_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(610, 237);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(123, 34);
            btnSalir.TabIndex = 22;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // frmReservas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(745, 283);
            Controls.Add(btnSalir);
            Controls.Add(btnNuevaReserva);
            Controls.Add(btnRegistrar);
            Controls.Add(lblReservas);
            Controls.Add(lblTotal);
            Controls.Add(lblItbis);
            Controls.Add(lblImporte);
            Controls.Add(cboTipo);
            Controls.Add(txtNoches);
            Controls.Add(txtHabitacion);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtTelefono);
            Controls.Add(label2);
            Controls.Add(txtHuesped);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "frmReservas";
            Text = "Hotel Brisas del Este - Reservas";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtHuesped;
        private Label label2;
        private TextBox txtTelefono;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtHabitacion;
        private TextBox txtNoches;
        private ComboBox cboTipo;
        private Label lblImporte;
        private Label lblItbis;
        private Label lblTotal;
        private Label lblReservas;
        private Button btnRegistrar;
        private Button btnNuevaReserva;
        private Button btnSalir;
        private ErrorProvider errorProvider1;
    }
}
