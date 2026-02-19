namespace RegistroUsuario
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            button2 = new Button();
            textDireccion = new TextBox();
            btnRegistrarse_Click = new Button();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            textTelefono = new TextBox();
            textCorreo2 = new TextBox();
            textCorreo = new TextBox();
            textDNI = new MaskedTextBox();
            textSegundoApellido = new TextBox();
            textPrimerApellido = new TextBox();
            textNombre = new TextBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(textDireccion);
            groupBox1.Controls.Add(btnRegistrarse_Click);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(textTelefono);
            groupBox1.Controls.Add(textCorreo2);
            groupBox1.Controls.Add(textCorreo);
            groupBox1.Controls.Add(textDNI);
            groupBox1.Controls.Add(textSegundoApellido);
            groupBox1.Controls.Add(textPrimerApellido);
            groupBox1.Controls.Add(textNombre);
            groupBox1.Location = new Point(14, 25);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(809, 447);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Registro Usuario";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // button2
            // 
            button2.Location = new Point(666, 411);
            button2.Name = "button2";
            button2.Size = new Size(106, 30);
            button2.TabIndex = 17;
            button2.Text = "Cancelar";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // textDireccion
            // 
            textDireccion.Location = new Point(215, 370);
            textDireccion.Name = "textDireccion";
            textDireccion.Size = new Size(556, 29);
            textDireccion.TabIndex = 15;
            // 
            // btnRegistrarse_Click
            // 
            btnRegistrarse_Click.Location = new Point(554, 411);
            btnRegistrarse_Click.Name = "btnRegistrarse_Click";
            btnRegistrarse_Click.Size = new Size(106, 30);
            btnRegistrarse_Click.TabIndex = 16;
            btnRegistrarse_Click.Text = "Registrase";
            btnRegistrarse_Click.UseVisualStyleBackColor = true;
            btnRegistrarse_Click.Click += button1_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(89, 370);
            label8.Name = "label8";
            label8.Size = new Size(78, 21);
            label8.TabIndex = 14;
            label8.Text = "Dirección:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(90, 326);
            label7.Name = "label7";
            label7.Size = new Size(71, 21);
            label7.TabIndex = 13;
            label7.Text = "Teléfono:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(89, 273);
            label6.Name = "label6";
            label6.Size = new Size(115, 21);
            label6.TabIndex = 12;
            label6.Text = "Repetir Correo:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(89, 230);
            label5.Name = "label5";
            label5.Size = new Size(61, 21);
            label5.TabIndex = 11;
            label5.Text = "Correo:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(89, 182);
            label4.Name = "label4";
            label4.Size = new Size(40, 21);
            label4.TabIndex = 10;
            label4.Text = "DNI:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(89, 133);
            label3.Name = "label3";
            label3.Size = new Size(90, 21);
            label3.TabIndex = 9;
            label3.Text = "2º Apellido:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(89, 85);
            label2.Name = "label2";
            label2.Size = new Size(90, 21);
            label2.TabIndex = 8;
            label2.Text = "1º Apellido:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(90, 40);
            label1.Name = "label1";
            label1.Size = new Size(71, 21);
            label1.TabIndex = 7;
            label1.Text = "Nombre:";
            // 
            // textTelefono
            // 
            textTelefono.Location = new Point(215, 318);
            textTelefono.Name = "textTelefono";
            textTelefono.Size = new Size(556, 29);
            textTelefono.TabIndex = 6;
            // 
            // textCorreo2
            // 
            textCorreo2.Location = new Point(215, 270);
            textCorreo2.Name = "textCorreo2";
            textCorreo2.Size = new Size(556, 29);
            textCorreo2.TabIndex = 5;
            // 
            // textCorreo
            // 
            textCorreo.Location = new Point(215, 223);
            textCorreo.Name = "textCorreo";
            textCorreo.Size = new Size(556, 29);
            textCorreo.TabIndex = 4;
            // 
            // textDNI
            // 
            textDNI.Location = new Point(215, 174);
            textDNI.Name = "textDNI";
            textDNI.Size = new Size(556, 29);
            textDNI.TabIndex = 3;
            // 
            // textSegundoApellido
            // 
            textSegundoApellido.Location = new Point(215, 126);
            textSegundoApellido.Name = "textSegundoApellido";
            textSegundoApellido.Size = new Size(556, 29);
            textSegundoApellido.TabIndex = 2;
            // 
            // textPrimerApellido
            // 
            textPrimerApellido.Location = new Point(215, 78);
            textPrimerApellido.Name = "textPrimerApellido";
            textPrimerApellido.Size = new Size(556, 29);
            textPrimerApellido.TabIndex = 1;
            // 
            // textNombre
            // 
            textNombre.Location = new Point(215, 33);
            textNombre.Name = "textNombre";
            textNombre.Size = new Size(556, 29);
            textNombre.TabIndex = 0;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(866, 501);
            Controls.Add(groupBox1);
            Name = "Form2";
            Text = "Form2";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox textCorreo;
        private MaskedTextBox textDNI;
        private TextBox textSegundoApellido;
        private TextBox textPrimerApellido;
        private TextBox textNombre;
        private TextBox textCorreo2;
        private Button button2;
        private TextBox textDireccion;
        private Button btnRegistrarse_Click;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox textTelefono;
    }
}