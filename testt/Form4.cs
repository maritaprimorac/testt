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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void btnIzracunaj_Click(object sender, EventArgs e)
        {
            lstStats.Items.Clear();
            List<string> rezultati = Admin.GetReturnedStats();
            foreach (string rezultat in rezultati)
            {
                lstStats.Items.Add(rezultat);
            }
        }
    }
}
