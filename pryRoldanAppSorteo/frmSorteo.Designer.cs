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
            txtnombre = new TextBox();
            lstfecha = new DateTimePicker();
            mtbParticipantes = new MaskedTextBox();
            SuspendLayout();
            // 
            // lblnombre
            // 
            lblnombre.AutoSize = true;
            lblnombre.Location = new Point(29, 28);
            lblnombre.Name = "lblnombre";
            lblnombre.Size = new Size(137, 20);
            lblnombre.TabIndex = 0;
            lblnombre.Text = "Nombre del Sorteo";
            // 
            // lblfecha
            // 
            lblfecha.AutoSize = true;
            lblfecha.Location = new Point(29, 107);
            lblfecha.Name = "lblfecha";
            lblfecha.Size = new Size(118, 20);
            lblfecha.TabIndex = 1;
            lblfecha.Text = "Fecha del sorteo";
            // 
            // lblparticipantes
            // 
            lblparticipantes.AutoSize = true;
            lblparticipantes.Location = new Point(29, 177);
            lblparticipantes.Name = "lblparticipantes";
            lblparticipantes.Size = new Size(180, 20);
            lblparticipantes.TabIndex = 2;
            lblparticipantes.Text = "Cantidad de participantes";
            // 
            // cmdre
            // 
            cmdre.Location = new Point(344, 269);
            cmdre.Margin = new Padding(3, 4, 3, 4);
            cmdre.Name = "cmdre";
            cmdre.Size = new Size(86, 40);
            cmdre.TabIndex = 3;
            cmdre.Text = "Registrar";
            cmdre.UseVisualStyleBackColor = true;
            cmdre.Click += cmdre_Click;
            // 
            // txtnombre
            // 
            txtnombre.Location = new Point(221, 28);
            txtnombre.Margin = new Padding(3, 4, 3, 4);
            txtnombre.Name = "txtnombre";
            txtnombre.Size = new Size(225, 27);
            txtnombre.TabIndex = 6;
            txtnombre.TextChanged += txtnombre_TextChanged;
            txtnombre.KeyPress += txtnombre_KeyPress_1;
            // 
            // lstfecha
            // 
            lstfecha.Format = DateTimePickerFormat.Short;
            lstfecha.Location = new Point(221, 99);
            lstfecha.Margin = new Padding(3, 4, 3, 4);
            lstfecha.Name = "lstfecha";
            lstfecha.Size = new Size(228, 27);
            lstfecha.TabIndex = 7;
            // 
            // mtbParticipantes
            // 
            mtbParticipantes.Enabled = false;
            mtbParticipantes.Location = new Point(221, 174);
            mtbParticipantes.Mask = "9999";
            mtbParticipantes.Name = "mtbParticipantes";
            mtbParticipantes.Size = new Size(228, 27);
            mtbParticipantes.TabIndex = 8;
            // 
            // frmSorteo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(501, 412);
            Controls.Add(mtbParticipantes);
            Controls.Add(lstfecha);
            Controls.Add(txtnombre);
            Controls.Add(cmdre);
            Controls.Add(lblparticipantes);
            Controls.Add(lblfecha);
            Controls.Add(lblnombre);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmSorteo";
            Text = "Registro Sorteo ";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblnombre;
        private Label lblfecha;
        private Label lblparticipantes;
        private Button cmdre;
        private TextBox txtnombre;
        private DateTimePicker lstfecha;
        private MaskedTextBox mtbParticipantes;
    }
}
