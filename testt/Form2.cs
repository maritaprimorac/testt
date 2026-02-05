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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void btnSpremi_Click(object sender, EventArgs e)
        {
            string Osoba = txtNaziv.Text;
            string Predmet = cbPredmet.Text;
            string datumPosudbe = dateTimePicker1.Value.ToString("dd.MM.yyyy");
            string rokVracanja = dateTimePicker2.Value.ToString("dd.MM.yyyy");

            string zapis=Osoba+ "|"+Predmet+"|"+datumPosudbe+"|"+rokVracanja;
            Admin.SaveLoan(zapis);
            MessageBox.Show("Posudba je spremljena.");

        }

        private void cbVraceno_CheckedChanged(object sender, EventArgs e)
        {
            string vraceno = cbVraceno.Checked ? "Da" : "Ne";
        }

        private void txtNaziv_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
