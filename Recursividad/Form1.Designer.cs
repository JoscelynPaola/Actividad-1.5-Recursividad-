namespace Recursividad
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
            txtnumeros = new TextBox();
            btnresultado = new Button();
            lblresultado = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(74, 15);
            label1.TabIndex = 0;
            label1.Text = "ingrese texto";
            // 
            // txtnumeros
            // 
            txtnumeros.Location = new Point(15, 31);
            txtnumeros.Name = "txtnumeros";
            txtnumeros.Size = new Size(112, 23);
            txtnumeros.TabIndex = 1;
            txtnumeros.Text = "1+2+3+4+5+6+7\r\n";
            // 
            // btnresultado
            // 
            btnresultado.Location = new Point(12, 77);
            btnresultado.Name = "btnresultado";
            btnresultado.Size = new Size(75, 23);
            btnresultado.TabIndex = 2;
            btnresultado.Text = "Resultado Suma:";
            btnresultado.UseVisualStyleBackColor = true;
            btnresultado.Click += btnresultado_Click;
            // 
            // lblresultado
            // 
            lblresultado.AutoSize = true;
            lblresultado.Location = new Point(17, 103);
            lblresultado.Name = "lblresultado";
            lblresultado.Size = new Size(56, 15);
            lblresultado.TabIndex = 3;
            lblresultado.Text = "resultado";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblresultado);
            Controls.Add(btnresultado);
            Controls.Add(txtnumeros);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtnumeros;
        private Button btnresultado;
        private Label lblresultado;
    }
}
