using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp23
{
    public partial class Form1 : Form
    {
        ListViewItem seciliSatir;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ListViewItem satir =new ListViewItem();
            satir.Text = textBox1.Text;
            satir.SubItems.Add(textBox2.Text);
            satir.SubItems.Add(numericUpDown1.Value.ToString());
            satir.SubItems.Add(numericUpDown2.Value.ToString());
            listView1.Items.Add(satir);

            textBox1.Clear();
            textBox2.Clear();
            numericUpDown1.Value = 0;
            numericUpDown2.Value = 0;
            textBox1.Focus();



        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            DialogResult deger = MessageBox.Show("Silek istediğinize emin misiniz ?,","Bilgilendirme",MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if(deger==DialogResult.Yes)
            {
                foreach (ListViewItem item in listView1.SelectedItems)
                {
                    listView1.Items.Remove(item);
                        }
            }
            else
            {
                MessageBox.Show("Silme İşlemi iptal Edildi.");
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listView1_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode== Keys.Delete)
                BtnSil_Click(null,null);
        }

        private void silToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BtnSil_Click(null, null);   
        }

        private void düzenleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            seciliSatir = listView1.SelectedItems[0];
            textBox1.Text = seciliSatir.Text;
            textBox2.Text = seciliSatir.SubItems[1].Text;
            numericUpDown1.Value=Convert.ToDecimal(seciliSatir.SubItems[2].Text);
            numericUpDown2.Value=Convert.ToDecimal(seciliSatir.SubItems[3].Text);

            

        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            seciliSatir.Text = textBox1.Text;
            seciliSatir.SubItems[1].Text = textBox2.Text;
            seciliSatir.SubItems[2].Text=numericUpDown1.Value.ToString();
            seciliSatir.SubItems[3].Text=numericUpDown2.Value.ToString();

            textBox1.Clear();
            textBox2.Clear();
            numericUpDown1.Value = 0;
            numericUpDown2.Value = 0;
            textBox1.Focus();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
