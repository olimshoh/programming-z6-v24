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
    public partial class koren2 : Form
    {
        public double N { get; set; }
        public double M { get; set; }
        public koren2()
        {
            InitializeComponent();
        }
        private void koren2_FormClosing(object sender, FormClosingEventArgs e)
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
                if (!double.TryParse(M_TB.Text, out double m))
                {
                    e.Cancel = true;
                    M_TB.Focus();
                    MessageBox.Show("Параметр M должен быть числом.", "Ошибка");
                    return;
                }
                if (m == 0)
                {
                    e.Cancel = true;
                    M_TB.Focus();
                    MessageBox.Show("Степень корня не может быть нулевой.", "Ошибка");
                    return;
                }
                // Если степень корня – чётное целое, то N >= 0
                if (Math.Abs(m % 2) < 0.001 && Math.Abs(m - Math.Round(m)) < 0.001 && n < 0)
                {
                    e.Cancel = true;
                    N_TB.Focus();
                    MessageBox.Show("При чётной целой степени корня число под корнем не может быть отрицательным.", "Ошибка");
                    return;
                }
                 N = n;
                 M = m;
            }

        }
    }
}
