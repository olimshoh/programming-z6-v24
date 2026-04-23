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
    public partial class koren3 : Form
    {
        public double N { get; set; }
        public double M { get; set; }
        public double K { get; set; }
        public koren3()
        {
            InitializeComponent();
        }
        private void koren3_FormClosing(object sender, FormClosingEventArgs e)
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
                if (!double.TryParse(K_TB.Text, out double k))
                {
                    e.Cancel = true;
                    K_TB.Focus();
                    MessageBox.Show("Параметр K должен быть числом.", "Ошибка");
                    return;
                }
                double exponent = k / m;
                if (n < 0 && Math.Abs(exponent - Math.Round(exponent)) > 1e-9)
                {
                    e.Cancel = true;
                    N_TB.Focus();
                    MessageBox.Show("При N < 0 показатель степени K/M должен быть целым числом.", "Ошибка");
                    return;
                }
                 N = n;
                 M = m;
                 K = k;
            }
        }

    }
}

