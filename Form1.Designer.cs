using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace WindowsFormsApp12
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.koren2_RB = new System.Windows.Forms.RadioButton();
            this.koren1_RB = new System.Windows.Forms.RadioButton();
            this.koren3_RB = new System.Windows.Forms.RadioButton();
            this.Spisok_LB = new System.Windows.Forms.ListBox();
            this.Change_B = new System.Windows.Forms.Button();
            this.Del_B = new System.Windows.Forms.Button();
            this.Add_B = new System.Windows.Forms.Button();
            this.Result_L = new System.Windows.Forms.Label();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.Control;
            this.groupBox1.Controls.Add(this.koren2_RB);
            this.groupBox1.Controls.Add(this.koren1_RB);
            this.groupBox1.Controls.Add(this.koren3_RB);
            this.groupBox1.Location = new System.Drawing.Point(251, 17);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(184, 115);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Вид добавление элемента";
            // 
            // koren2_RB
            // 
            this.koren2_RB.AutoSize = true;
            this.koren2_RB.Location = new System.Drawing.Point(13, 48);
            this.koren2_RB.Name = "koren2_RB";
            this.koren2_RB.Size = new System.Drawing.Size(67, 17);
            this.koren2_RB.TabIndex = 6;
            this.koren2_RB.TabStop = true;
            this.koren2_RB.Text = "корень2";
            this.koren2_RB.UseVisualStyleBackColor = true;
            // 
            // koren1_RB
            // 
            this.koren1_RB.AutoSize = true;
            this.koren1_RB.Location = new System.Drawing.Point(13, 25);
            this.koren1_RB.Name = "koren1_RB";
            this.koren1_RB.Size = new System.Drawing.Size(67, 17);
            this.koren1_RB.TabIndex = 5;
            this.koren1_RB.TabStop = true;
            this.koren1_RB.Text = "корень1";
            this.koren1_RB.UseVisualStyleBackColor = true;
            // 
            // koren3_RB
            // 
            this.koren3_RB.AutoSize = true;
            this.koren3_RB.Location = new System.Drawing.Point(13, 71);
            this.koren3_RB.Name = "koren3_RB";
            this.koren3_RB.Size = new System.Drawing.Size(67, 17);
            this.koren3_RB.TabIndex = 7;
            this.koren3_RB.TabStop = true;
            this.koren3_RB.Text = "корень3";
            this.koren3_RB.UseVisualStyleBackColor = true;
            // 
            // Spisok_LB
            // 
            this.Spisok_LB.BackColor = System.Drawing.Color.White;
            this.Spisok_LB.FormattingEnabled = true;
            this.Spisok_LB.Location = new System.Drawing.Point(12, 12);
            this.Spisok_LB.Name = "Spisok_LB";
            this.Spisok_LB.Size = new System.Drawing.Size(225, 225);
            this.Spisok_LB.TabIndex = 1;
            this.Spisok_LB.SelectedIndexChanged += new System.EventHandler(this.Spisok_LB_SelectedIndexChanged);
            // 
            // Change_B
            // 
            this.Change_B.Location = new System.Drawing.Point(12, 243);
            this.Change_B.Name = "Change_B";
            this.Change_B.Size = new System.Drawing.Size(110, 25);
            this.Change_B.TabIndex = 2;
            this.Change_B.Text = "Изменить";
            this.Change_B.UseVisualStyleBackColor = true;
            this.Change_B.Click += new System.EventHandler(this.Change_B_Click);
            // 
            // Del_B
            // 
            this.Del_B.Location = new System.Drawing.Point(128, 243);
            this.Del_B.Name = "Del_B";
            this.Del_B.Size = new System.Drawing.Size(110, 25);
            this.Del_B.TabIndex = 3;
            this.Del_B.Text = "Удалить";
            this.Del_B.UseVisualStyleBackColor = true;
            this.Del_B.Click += new System.EventHandler(this.Del_B_Click);
            // 
            // Add_B
            // 
            this.Add_B.Location = new System.Drawing.Point(251, 138);
            this.Add_B.Name = "Add_B";
            this.Add_B.Size = new System.Drawing.Size(184, 23);
            this.Add_B.TabIndex = 4;
            this.Add_B.Text = "Добавит";
            this.Add_B.UseVisualStyleBackColor = true;
            this.Add_B.Click += new System.EventHandler(this.Add_B_Click);
            // 
            // Result_L
            // 
            this.Result_L.AutoSize = true;
            this.Result_L.Location = new System.Drawing.Point(244, 249);
            this.Result_L.Name = "Result_L";
            this.Result_L.Size = new System.Drawing.Size(65, 13);
            this.Result_L.TabIndex = 8;
            this.Result_L.Text = "Результать";
            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(310, 246);
            this.txtResult.Name = "txtResult";
            this.txtResult.ReadOnly = true;
            this.txtResult.Size = new System.Drawing.Size(125, 20);
            this.txtResult.TabIndex = 9;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(454, 291);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.Result_L);
            this.Controls.Add(this.Add_B);
            this.Controls.Add(this.Del_B);
            this.Controls.Add(this.Change_B);
            this.Controls.Add(this.Spisok_LB);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ListBox Spisok_LB;
        private System.Windows.Forms.Button Change_B;
        private System.Windows.Forms.Button Del_B;
        private System.Windows.Forms.Button Add_B;
        private System.Windows.Forms.RadioButton koren1_RB;
        private System.Windows.Forms.RadioButton koren2_RB;
        private System.Windows.Forms.RadioButton koren3_RB;
        private System.Windows.Forms.Label Result_L;
        private System.Windows.Forms.TextBox txtResult;
    }
}

