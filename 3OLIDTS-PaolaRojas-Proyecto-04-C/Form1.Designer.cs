namespace _3OLIDTS_PaolaRojas_Proyecto_04_C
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
            lbNombre = new Label();
            lbApellidos = new Label();
            lbTelefono = new Label();
            lbEstatura = new Label();
            tbEstatura = new TextBox();
            tbTelefono = new TextBox();
            tbApellidos = new TextBox();
            tbNombre = new TextBox();
            lbEdad = new Label();
            tbEdad = new TextBox();
            gbGenero = new GroupBox();
            rbFemenino = new RadioButton();
            rbMasculino = new RadioButton();
            btnGuardar = new Button();
            btnLimpiar = new Button();
            gbGenero.SuspendLayout();
            SuspendLayout();
            // 
            // lbNombre
            // 
            lbNombre.AutoSize = true;
            lbNombre.Location = new Point(44, 47);
            lbNombre.Name = "lbNombre";
            lbNombre.Size = new Size(83, 20);
            lbNombre.TabIndex = 0;
            lbNombre.Text = "Nombre(s):";
            lbNombre.Click += label1_Click;
            // 
            // lbApellidos
            // 
            lbApellidos.AutoSize = true;
            lbApellidos.Location = new Point(44, 97);
            lbApellidos.Name = "lbApellidos";
            lbApellidos.Size = new Size(75, 20);
            lbApellidos.TabIndex = 1;
            lbApellidos.Text = "Apellidos:";
            // 
            // lbTelefono
            // 
            lbTelefono.AutoSize = true;
            lbTelefono.Location = new Point(44, 139);
            lbTelefono.Name = "lbTelefono";
            lbTelefono.Size = new Size(70, 20);
            lbTelefono.TabIndex = 2;
            lbTelefono.Text = "Teléfono:";
            // 
            // lbEstatura
            // 
            lbEstatura.AutoSize = true;
            lbEstatura.Location = new Point(44, 186);
            lbEstatura.Name = "lbEstatura";
            lbEstatura.Size = new Size(65, 20);
            lbEstatura.TabIndex = 3;
            lbEstatura.Text = "Estatura:";
            // 
            // tbEstatura
            // 
            tbEstatura.Location = new Point(123, 186);
            tbEstatura.Name = "tbEstatura";
            tbEstatura.Size = new Size(125, 27);
            tbEstatura.TabIndex = 4;
            // 
            // tbTelefono
            // 
            tbTelefono.Location = new Point(123, 136);
            tbTelefono.Name = "tbTelefono";
            tbTelefono.Size = new Size(125, 27);
            tbTelefono.TabIndex = 5;
            // 
            // tbApellidos
            // 
            tbApellidos.Location = new Point(123, 97);
            tbApellidos.Name = "tbApellidos";
            tbApellidos.Size = new Size(125, 27);
            tbApellidos.TabIndex = 6;
            // 
            // tbNombre
            // 
            tbNombre.Location = new Point(123, 44);
            tbNombre.Name = "tbNombre";
            tbNombre.Size = new Size(125, 27);
            tbNombre.TabIndex = 7;
            // 
            // lbEdad
            // 
            lbEdad.AutoSize = true;
            lbEdad.Location = new Point(44, 227);
            lbEdad.Name = "lbEdad";
            lbEdad.Size = new Size(46, 20);
            lbEdad.TabIndex = 8;
            lbEdad.Text = "Edad:";
            // 
            // tbEdad
            // 
            tbEdad.Location = new Point(123, 227);
            tbEdad.Name = "tbEdad";
            tbEdad.Size = new Size(125, 27);
            tbEdad.TabIndex = 9;
            // 
            // gbGenero
            // 
            gbGenero.Controls.Add(rbFemenino);
            gbGenero.Controls.Add(rbMasculino);
            gbGenero.Location = new Point(44, 286);
            gbGenero.Name = "gbGenero";
            gbGenero.Size = new Size(323, 125);
            gbGenero.TabIndex = 10;
            gbGenero.TabStop = false;
            gbGenero.Text = "Genero";
            // 
            // rbFemenino
            // 
            rbFemenino.AutoSize = true;
            rbFemenino.Location = new Point(187, 61);
            rbFemenino.Name = "rbFemenino";
            rbFemenino.Size = new Size(95, 24);
            rbFemenino.TabIndex = 12;
            rbFemenino.TabStop = true;
            rbFemenino.Text = "Femenino";
            rbFemenino.UseVisualStyleBackColor = true;
            rbFemenino.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // rbMasculino
            // 
            rbMasculino.AutoSize = true;
            rbMasculino.Location = new Point(6, 61);
            rbMasculino.Name = "rbMasculino";
            rbMasculino.Size = new Size(97, 24);
            rbMasculino.TabIndex = 11;
            rbMasculino.TabStop = true;
            rbMasculino.Text = "Masculino";
            rbMasculino.UseVisualStyleBackColor = true;
            rbMasculino.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(50, 457);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 29);
            btnGuardar.TabIndex = 11;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(211, 457);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(94, 29);
            btnLimpiar.TabIndex = 12;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(661, 636);
            Controls.Add(btnLimpiar);
            Controls.Add(btnGuardar);
            Controls.Add(gbGenero);
            Controls.Add(tbEdad);
            Controls.Add(lbEdad);
            Controls.Add(tbNombre);
            Controls.Add(tbApellidos);
            Controls.Add(tbTelefono);
            Controls.Add(tbEstatura);
            Controls.Add(lbEstatura);
            Controls.Add(lbTelefono);
            Controls.Add(lbApellidos);
            Controls.Add(lbNombre);
            Name = "Form1";
            Text = "Form1";
            gbGenero.ResumeLayout(false);
            gbGenero.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbNombre;
        private Label lbApellidos;
        private Label lbTelefono;
        private Label lbEstatura;
        private TextBox tbEstatura;
        private TextBox tbTelefono;
        private TextBox tbApellidos;
        private TextBox tbNombre;
        private Label lbEdad;
        private TextBox tbEdad;
        private GroupBox gbGenero;
        private RadioButton rbMasculino;
        private RadioButton rbFemenino;
        private Button btnGuardar;
        private Button btnLimpiar;
    }
}
