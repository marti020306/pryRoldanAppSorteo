namespace pryRoldanAppSorteo
{
    public partial class frmSorteo : Form
    {
        public frmSorteo()
        {
            InitializeComponent();

        }

        string[] nombres = new string[20];
        string[] participantes = new string[20];
        int indice = 0;

        private void txtnombre_TextChanged(object sender, EventArgs e)
        {
            if (txtnombre.Text != "")
            {
                mtbParticipantes.Enabled = true;
            }
            else
            {
                mtbParticipantes.Enabled = false;
            }


        }


        private void cmdre_Click(object sender, EventArgs e)
        {

            if (indice < 20)
            {
                if (txtnombre.Text != "" && mtbParticipantes.Text != "")
                {

                    nombres[indice] = txtnombre.Text;
                    participantes[indice] = mtbParticipantes.Text;
                    indice++;

                    MessageBox.Show("Datos registrados correctamente.");

                    txtnombre.Clear();
                    mtbParticipantes.Clear();
                    cmdre.Enabled = false;
                }
                else
                {
                    MessageBox.Show("Debe completar ambos campos.");
                }
            }
            else
            {
                MessageBox.Show("Ya se registraron los 20 datos.");
            }


        }

        private void txtnombre_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }
    }
}
