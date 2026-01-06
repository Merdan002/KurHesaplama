using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KurHesaplama
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbDoviz.Items.Add("Dolar");
            cmbDoviz.Items.Add("Euro");
            cmbDoviz.SelectedIndex = 0;
        }

        private void btnCevir_Click(object sender, EventArgs e)
        {
            double tl = Convert.ToDouble(txtTl.Text);
            double sonuc = 0;

            if (cmbDoviz.SelectedItem.ToString() == "Dolar")
            {
                sonuc = tl / 30;   // örnek dolar kuru
            }
            else if (cmbDoviz.SelectedItem.ToString() == "Euro")
            {
                sonuc = tl / 33;   // örnek euro kuru
            }

            txtSonuc.Text = sonuc.ToString("0.00");
        }

        private void cmbDoviz_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
