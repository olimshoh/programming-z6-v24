using System;
using System.Windows.Forms;
namespace WindowsFormsApp12
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void UpdateResult(TFunction func)
        {
            try
            {
                double res = func.Calc();
                txtResult.Text = res.ToString("F4");
            }
            catch (Exception ex)
            {
                txtResult.Text = "Ошибка: " + ex.Message;
            }
        }
        private void Add_B_Click(object sender, EventArgs e)
        {
            if (koren1_RB.Checked)
            {
                koren1 dialog = new koren1();
                dialog.Text = "Добавление Корень1";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    TRoot1 func = new TRoot1(Convert.ToDouble(dialog.N_TB.Text));
                    Spisok_LB.Items.Add(func);
                }
            }
            else if (koren2_RB.Checked)
            {
                koren2 dialog = new koren2();
                dialog.Text = "Добавление Корень2";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    TRoot2 func = new TRoot2(Convert.ToDouble(dialog.N_TB.Text), Convert.ToDouble(dialog.M_TB.Text));
                    Spisok_LB.Items.Add(func);
                }
            }
            else 
            {
                koren3 dialog = new koren3();
                dialog.Text = "Добавление Корень3";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    TRoot3 func = new TRoot3(Convert.ToDouble(dialog.N_TB.Text), Convert.ToDouble(dialog.M_TB.Text) ,Convert.ToDouble(dialog.K_TB.Text));
                    Spisok_LB.Items.Add(func);
                }
            }
        }
        private void Change_B_Click(object sender, EventArgs e)
        {
            if (Spisok_LB.SelectedIndex < 0)
            {
                MessageBox.Show("Не выбран элемент в списке", "Информация");
            }
            if (Spisok_LB.SelectedItem is TRoot1 root1)
            {
                koren1 dialog = new koren1();
                dialog.Text = "Изменение Корень1";
                dialog.N_TB.Text = root1.N.ToString();
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    root1.N = Convert.ToDouble(dialog.N_TB.Text);
                    Spisok_LB.Items[Spisok_LB.SelectedIndex] = root1;
          
                    UpdateResult(root1);
                }
            }
            else if (Spisok_LB.SelectedItem is TRoot2 root2)
            {
                koren2 dialog = new koren2();
                dialog.Text = "Изменение Корень2";
                dialog.N_TB.Text = root2.N.ToString();
                dialog.M_TB.Text = root2.M.ToString();
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    root2.N = Convert.ToDouble(dialog.N_TB.Text);
                    root2.M = Convert.ToDouble(dialog.M_TB.Text);
                    Spisok_LB.Items[Spisok_LB.SelectedIndex] = root2;
                    UpdateResult(root2);
                }
            }
            else if (Spisok_LB.SelectedItem is TRoot3 root3)
            {
                koren3 dialog = new koren3();
                dialog.Text = "Изменение Корень3";
                dialog.N_TB.Text = root3.N.ToString();
                dialog.M_TB.Text = root3.M.ToString();
                dialog.K_TB.Text = root3.K.ToString();
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    root3.N = Convert.ToDouble(dialog.N_TB.Text);
                    root3.M = Convert.ToDouble(dialog.M_TB.Text);
                    root3.K = Convert.ToDouble(dialog.K_TB.Text);
                    Spisok_LB.Items[Spisok_LB.SelectedIndex] = root3;
                    UpdateResult(root3);
                }
            }
        }
        private void Del_B_Click(object sender, EventArgs e)
        {
            if (Spisok_LB.SelectedIndex >= 0)
                Spisok_LB.Items.RemoveAt(Spisok_LB.SelectedIndex);
        }
        private void Spisok_LB_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Spisok_LB.SelectedItem is TFunction func)
                UpdateResult(func);
        }
    }
}
