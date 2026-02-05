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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            lstStats.Items.Clear();
            foreach (string s in Admin.GetCountByClass())
            {
                lstStats.Items.Add(s);
            }
        }

        private void Statistika_razreda_Load(object sender, EventArgs e)
        {

        }
    }
}
