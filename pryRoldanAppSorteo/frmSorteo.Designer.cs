namespace pryRoldanAppSorteo
{
    partial class frmSorteo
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
            lblnombre = new Label();
            lblfecha = new Label();
            lblparticipantes = new Label();
            cmdre = new Button();
            textBox1 = new TextBox();
            txtnombre = new TextBox();
            lstfecha = new DateTimePicker();
            SuspendLayout();
            // 
            // lblnombre
            // 
            lblnombre.AutoSize = true;
            lblnombre.Location = new Point(25, 21);
            lblnombre.Name = "lblnombre";
            lblnombre.Size = new Size(107, 15);
            lblnombre.TabIndex = 0;
            lblnombre.Text = "Nombre del Sorteo";
            // 
            // lblfecha
            // 
            lblfecha.AutoSize = true;
            lblfecha.Location = new Point(25, 80);
            lblfecha.Name = "lblfecha";
            lblfecha.Size = new Size(93, 15);
            lblfecha.TabIndex = 1;
            lblfecha.Text = "Fecha del sorteo";
            // 
            // lblparticipantes
            // 
            lblparticipantes.AutoSize = true;
            lblparticipantes.Location = new Point(25, 133);
            lblparticipantes.Name = "lblparticipantes";
            lblparticipantes.Size = new Size(142, 15);
            lblparticipantes.TabIndex = 2;
            lblparticipantes.Text = "Cantidad de participantes";
            // 
            // cmdre
            // 
            cmdre.Location = new Point(301, 209);
            cmdre.Name = "cmdre";
            cmdre.Size = new Size(75, 23);
            cmdre.TabIndex = 3;
            cmdre.Text = "Registrar";
            cmdre.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(193, 125);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(197, 23);
            textBox1.TabIndex = 4;
            textBox1.TextChanged += this.textBox1_TextChanged;
            // 
            // txtnombre
            // 
            txtnombre.Location = new Point(193, 21);
            txtnombre.Name = "txtnombre";
            txtnombre.Size = new Size(197, 23);
            txtnombre.TabIndex = 6;
            // 
            // lstfecha
            // 
            lstfecha.Location = new Point(193, 74);
            lstfecha.Name = "lstfecha";
            lstfecha.Size = new Size(200, 23);
            lstfecha.TabIndex = 7;
            // 
            // frmSorteo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(438, 309);
            Controls.Add(lstfecha);
            Controls.Add(txtnombre);
            Controls.Add(textBox1);
            Controls.Add(cmdre);
            Controls.Add(lblparticipantes);
            Controls.Add(lblfecha);
            Controls.Add(lblnombre);
            Name = "frmSorteo";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblnombre;
        private Label lblfecha;
        private Label lblparticipantes;
        private Button cmdre;
        private TextBox textBox1;
        private TextBox txtnombre;
        private DateTimePicker lstfecha;
    }
}
