namespace RegistroUsuario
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
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            button1 = new Button();
            textUsuario = new Label();
            textContraseña = new Label();
            linkLabel1 = new LinkLabel();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(241, 132);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(258, 29);
            textBox1.TabIndex = 0;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(241, 213);
            textBox2.Name = "textBox2";
            textBox2.PasswordChar = '*';
            textBox2.Size = new Size(258, 29);
            textBox2.TabIndex = 1;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // button1
            // 
            button1.Location = new Point(315, 273);
            button1.Name = "button1";
            button1.Size = new Size(106, 30);
            button1.TabIndex = 2;
            button1.Text = "Acceder";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // textUsuario
            // 
            textUsuario.AutoSize = true;
            textUsuario.Location = new Point(241, 93);
            textUsuario.Name = "textUsuario";
            textUsuario.Size = new Size(67, 21);
            textUsuario.TabIndex = 3;
            textUsuario.Text = "Usuario:";
            // 
            // textContraseña
            // 
            textContraseña.AutoSize = true;
            textContraseña.Location = new Point(241, 174);
            textContraseña.Name = "textContraseña";
            textContraseña.Size = new Size(92, 21);
            textContraseña.TabIndex = 4;
            textContraseña.Text = "Contraseña:";
            textContraseña.Click += textContraseña_Click;
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Location = new Point(315, 306);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(101, 21);
            linkLabel1.TabIndex = 5;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "O registrate...";
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(744, 420);
            Controls.Add(linkLabel1);
            Controls.Add(textContraseña);
            Controls.Add(textUsuario);
            Controls.Add(button1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox textBox2;
        private Button button1;
        private Label textUsuario;
        private Label textContraseña;
        private LinkLabel linkLabel1;
    }
}
