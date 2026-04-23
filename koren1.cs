using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace WindowsFormsApp12
{
    public partial class koren1 : Form
    {
        public double N { get; set; }
        public koren1()
        {
            InitializeComponent();
        }
        private void koren1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.DialogResult == DialogResult.OK)
            {
                if (!double.TryParse(N_TB.Text, out double n))
                {
                    e.Cancel = true;
                    N_TB.Focus();
                    MessageBox.Show("Параметр N должен быть числом.", "Ошибка");
                    return;
                }
                if (n < 0)
                {
                    e.Cancel = true;
                    N_TB.Focus();
                    MessageBox.Show("Число под квадратным корнем не может быть отрицательным.", "Ошибка");
                    return;
                }
                 N = n;
            }
        }
    }
}
