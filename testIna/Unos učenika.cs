using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace testIna
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void Unos_učenika_Load(object sender, EventArgs e)
        {

        }

        private void btnSpremi_Click(object sender, EventArgs e)
        {
            if (txtIme.Text == "" || txtPrezime.Text == "" || cbRazred.Text == "" || dateTimePicker1.Text == "" || Izostanci.Text == "" || Opravdano.Text == "")
            {
                MessageBox.Show("Sva polja su obavezna!");
            }
             else
            {
                MessageBox.Show("Učenik je uspješno spremljen!");
            }
            string zapis=
                txtIme.Text + "," + txtPrezime.Text + "," + cbRazred.Text + "," + dateTimePicker1.Text + "," + Izostanci.Text + "," + Opravdano.Text;
            Admin.SaveStudent(zapis);
            MessageBox.Show("Učenik je uspješno spremljen!");
            this.Close();
        }
    }
}
