using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _04_myVer
{
    public partial class Form2 : Form
    {
        public int myWidth { get; set; }
        public Color myColor { get; set; }

        public Form2()
        {
            InitializeComponent();
        }

        private void hScrollBar1_Scroll(object sender, ScrollEventArgs e)
        {
            //2.4.6
            myColor = Color.FromArgb(hScrollBar1.Value, hScrollBar2.Value, hScrollBar3.Value);
            label2.Text = hScrollBar1.Value.ToString();
            label4.Text = hScrollBar2.Value.ToString();
            label6.Text = hScrollBar3.Value.ToString();
            label7.Invalidate();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            hScrollBar1.Value = myColor.R;
            hScrollBar2.Value = myColor.G;
            hScrollBar3.Value = myColor.B;
            label2.Text = myColor.R.ToString();
            label4.Text = myColor.G.ToString();
            label6.Text = myColor.B.ToString();
            string[] items = { "2", "4", "6", "8", "10" };
            comboBox1.Items.AddRange(items);
            comboBox1.SelectedText = myWidth.ToString();
            label7.Invalidate();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((ComboBox)sender != null)
            {
                myWidth = int.Parse(comboBox1.SelectedItem.ToString());
                label7.Invalidate();
            }
        }

        private void comboBox1_TextChanged(object sender, EventArgs e)
        {
            if ((ComboBox)sender != null)
            {
                myWidth = int.Parse(comboBox1.Text);
                label7.Invalidate();
            }
        }

        private void label7_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawLine(new Pen(myColor, myWidth), 0, label7.Height/2, label7.Width, label7.Height / 2);
        }
    }
}
