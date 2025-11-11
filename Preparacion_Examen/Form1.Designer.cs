namespace Preparacion_Examen
{
    partial class Form1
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            cmbTipoDocumento = new ComboBox();
            txtDocumento = new TextBox();
            txtNombres = new TextBox();
            txtApellidos = new TextBox();
            txtCelular = new TextBox();
            txtMail = new TextBox();
            rbSexoM = new RadioButton();
            rbSexoF = new RadioButton();
            lblEstado = new Label();
            panel1 = new Panel();
            btnConsultar = new Button();
            panel2 = new Panel();
            btnNuevo = new Button();
            btnSalir = new Button();
            btnLimpiar = new Button();
            btnInactivar = new Button();
            btnActualizar = new Button();
            btnCrear = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 43);
            label1.Name = "label1";
            label1.Size = new Size(124, 23);
            label1.TabIndex = 0;
            label1.Text = "Tipo de Documento:";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 81);
            label2.Name = "label2";
            label2.Size = new Size(124, 23);
            label2.TabIndex = 1;
            label2.Text = "Documento:";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 121);
            label3.Name = "label3";
            label3.Size = new Size(124, 23);
            label3.TabIndex = 2;
            label3.Text = "Nombres:";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 167);
            label4.Name = "label4";
            label4.Size = new Size(124, 23);
            label4.TabIndex = 3;
            label4.Text = "Apellidos:";
            label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(12, 207);
            label5.Name = "label5";
            label5.Size = new Size(124, 23);
            label5.TabIndex = 4;
            label5.Text = "Sexo:";
            label5.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label6
            // 
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(12, 251);
            label6.Name = "label6";
            label6.Size = new Size(124, 23);
            label6.TabIndex = 5;
            label6.Text = "Celular:";
            label6.TextAlign = ContentAlignment.MiddleRight;
            label6.Click += label6_Click;
            // 
            // label7
            // 
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(12, 292);
            label7.Name = "label7";
            label7.Size = new Size(124, 23);
            label7.TabIndex = 6;
            label7.Text = "Mail:";
            label7.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label8
            // 
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(12, 336);
            label8.Name = "label8";
            label8.Size = new Size(124, 23);
            label8.TabIndex = 7;
            label8.Text = "Estado:";
            label8.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cmbTipoDocumento
            // 
            cmbTipoDocumento.FormattingEnabled = true;
            cmbTipoDocumento.Items.AddRange(new object[] { "CEDULA", "RUC" });
            cmbTipoDocumento.Location = new Point(178, 44);
            cmbTipoDocumento.Name = "cmbTipoDocumento";
            cmbTipoDocumento.Size = new Size(121, 23);
            cmbTipoDocumento.TabIndex = 8;
            // 
            // txtDocumento
            // 
            txtDocumento.Location = new Point(178, 82);
            txtDocumento.Name = "txtDocumento";
            txtDocumento.Size = new Size(233, 23);
            txtDocumento.TabIndex = 9;
            // 
            // txtNombres
            // 
            txtNombres.Location = new Point(178, 122);
            txtNombres.Name = "txtNombres";
            txtNombres.Size = new Size(233, 23);
            txtNombres.TabIndex = 10;
            // 
            // txtApellidos
            // 
            txtApellidos.Location = new Point(178, 168);
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(233, 23);
            txtApellidos.TabIndex = 11;
            // 
            // txtCelular
            // 
            txtCelular.Location = new Point(178, 251);
            txtCelular.Name = "txtCelular";
            txtCelular.Size = new Size(100, 23);
            txtCelular.TabIndex = 13;
            // 
            // txtMail
            // 
            txtMail.Location = new Point(178, 292);
            txtMail.Name = "txtMail";
            txtMail.Size = new Size(233, 23);
            txtMail.TabIndex = 14;
            // 
            // rbSexoM
            // 
            rbSexoM.AutoSize = true;
            rbSexoM.Location = new Point(178, 209);
            rbSexoM.Name = "rbSexoM";
            rbSexoM.Size = new Size(80, 19);
            rbSexoM.TabIndex = 16;
            rbSexoM.TabStop = true;
            rbSexoM.Text = "Masculino";
            rbSexoM.UseVisualStyleBackColor = true;
            // 
            // rbSexoF
            // 
            rbSexoF.AutoSize = true;
            rbSexoF.Location = new Point(264, 209);
            rbSexoF.Name = "rbSexoF";
            rbSexoF.Size = new Size(78, 19);
            rbSexoF.TabIndex = 17;
            rbSexoF.TabStop = true;
            rbSexoF.Text = "Femenino";
            rbSexoF.UseVisualStyleBackColor = true;
            // 
            // lblEstado
            // 
            lblEstado.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstado.Location = new Point(178, 336);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(195, 23);
            lblEstado.TabIndex = 18;
            lblEstado.Text = "Estado";
            lblEstado.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnConsultar);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Right;
            panel1.Location = new Point(425, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(278, 367);
            panel1.TabIndex = 19;
            // 
            // btnConsultar
            // 
            btnConsultar.Dock = DockStyle.Fill;
            btnConsultar.Location = new Point(0, 0);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(278, 187);
            btnConsultar.TabIndex = 1;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnNuevo);
            panel2.Controls.Add(btnSalir);
            panel2.Controls.Add(btnLimpiar);
            panel2.Controls.Add(btnInactivar);
            panel2.Controls.Add(btnActualizar);
            panel2.Controls.Add(btnCrear);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 187);
            panel2.Name = "panel2";
            panel2.Size = new Size(278, 180);
            panel2.TabIndex = 0;
            // 
            // btnNuevo
            // 
            btnNuevo.Dock = DockStyle.Top;
            btnNuevo.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNuevo.Location = new Point(0, 149);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(278, 28);
            btnNuevo.TabIndex = 5;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnSalir
            // 
            btnSalir.Dock = DockStyle.Top;
            btnSalir.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSalir.Location = new Point(0, 121);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(278, 28);
            btnSalir.TabIndex = 4;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Dock = DockStyle.Top;
            btnLimpiar.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLimpiar.Location = new Point(0, 90);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(278, 31);
            btnLimpiar.TabIndex = 3;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnInactivar
            // 
            btnInactivar.Dock = DockStyle.Top;
            btnInactivar.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnInactivar.Location = new Point(0, 56);
            btnInactivar.Name = "btnInactivar";
            btnInactivar.Size = new Size(278, 34);
            btnInactivar.TabIndex = 2;
            btnInactivar.Text = "Inactivar";
            btnInactivar.UseVisualStyleBackColor = true;
            btnInactivar.Click += btnInactivar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Dock = DockStyle.Top;
            btnActualizar.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnActualizar.Location = new Point(0, 31);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(278, 25);
            btnActualizar.TabIndex = 1;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnCrear
            // 
            btnCrear.Dock = DockStyle.Top;
            btnCrear.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCrear.Location = new Point(0, 0);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(278, 31);
            btnCrear.TabIndex = 0;
            btnCrear.Text = "Crear";
            btnCrear.UseVisualStyleBackColor = true;
            btnCrear.Click += btnCrear_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(703, 367);
            Controls.Add(panel1);
            Controls.Add(lblEstado);
            Controls.Add(rbSexoF);
            Controls.Add(rbSexoM);
            Controls.Add(txtMail);
            Controls.Add(txtCelular);
            Controls.Add(txtApellidos);
            Controls.Add(txtNombres);
            Controls.Add(txtDocumento);
            Controls.Add(cmbTipoDocumento);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Cliente";
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private ComboBox cmbTipoDocumento;
        private TextBox txtDocumento;
        private TextBox txtNombres;
        private TextBox txtApellidos;
        private TextBox txtCelular;
        private TextBox txtMail;
        private RadioButton rbSexoM;
        private RadioButton rbSexoF;
        private Label lblEstado;
        private Panel panel1;
        private Panel panel2;
        private Button btnCrear;
        private Button btnSalir;
        private Button btnLimpiar;
        private Button btnInactivar;
        private Button btnActualizar;
        private Button btnNuevo;
        private Button btnConsultar;
    }
}
