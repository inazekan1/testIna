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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        public void btnPretrazi_Click(object sender, EventArgs e)
        {
            lstUcenici.Items.Clear();
            foreach (string s in Admin.SearchByName(txtUpit.Text))
            {
                lstUcenici.Items.Add(s);
            }
        }
        public void lstUcenici_DoubleClick(object sender, EventArgs e)
        {
            if(lstUcenici.SelectedItem != null)
            {
                string odabraniUcenik = lstUcenici.SelectedItem.ToString();
                string [] dijelovi = odabraniUcenik.Split(',');
                string detalji = $"Ime: {dijelovi[0]}\nPrezime: {dijelovi[1]}\nRazred: {dijelovi[2]}\nDatum rođenja: {dijelovi[3]}\nBroj izostanaka: {dijelovi[4]}\nBroj opravdanih izostanaka: {dijelovi[5]}";
                MessageBox.Show(detalji, "Detelji učenika");
            }
        }
    }
}
