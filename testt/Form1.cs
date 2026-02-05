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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 prikaz = new Form3();
            prikaz.ShowDialog();

        }

        private void btnUnos_Click(object sender, EventArgs e)
        {
            Form2 unos = new Form2();
            unos.ShowDialog();

        }

        private void btnStatistika_Click(object sender, EventArgs e)
        {
            Form4 statistika = new Form4();
        }

        private void btnIzlaz_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
