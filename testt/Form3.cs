using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace testt
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void btnOsvjezi_Click(object sender, EventArgs e)
        {
            lstLoans.Items.Clear();
            List<string> loans = Admin.GetAllAsStrings();
            foreach (string loan in loans)
            {
                lstLoans.Items.Add(loan);
            }
        }

        private void btnPretrazi_Click(object sender, EventArgs e)
        {
            lstLoans.Items.Clear();
            List<string> rezultati = Admin.SearchByPersonOrItem(btnPretrazi.Text);
            foreach (string rezultat in rezultati)
            {
                lstLoans.Items.Add(rezultat);
            }   
        }

        private void lstLoans_DoubleClick(object sender, EventArgs e)
        {
            if (lstLoans.SelectedItem != null)
            {
                string selectedLoan = lstLoans.SelectedItem.ToString();
               selectedLoan.Split('|');
                MessageBox.Show("Detalji posudbe:\n" + selectedLoan);
            }

        }

        private void lstLoans_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
