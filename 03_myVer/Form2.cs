using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _03_myVer
{
    public partial class Form2 : Form
    {
        private Color currentColor;
        private int currentWidth;
        public int setWidth
        {
            get
            {
                return currentWidth;
            }
            set
            {
                currentWidth = value;
                listBox1.SelectedIndex = currentWidth - 1;
            }
        }
        public Color setColor
        {
            get
            {
                return currentColor;
            }
            set
            {
                currentColor = value;
                setRadioButton_checked();
            }
        }
        public Form2()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            currentColor = Color.Black;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            currentColor = Color.Red;
        }
        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            currentColor = Color.Blue;
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            currentColor = Color.Green;
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            currentWidth = ((ListBox)sender).SelectedIndex + 1;
        }
        private void setRadioButton_checked()
        {
            if (currentColor == Color.Black)
            {
                radioButton1.Checked = true;
            }
            else if (currentColor == Color.Red)
            {
                radioButton2.Checked = true;
            }
            else if (currentColor == Color.Blue)
            {
                radioButton3.Checked = true;
            }
            else if (currentColor == Color.Green)
            {
                radioButton4.Checked = true;
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            //listBox1.SelectedIndex = currentWidth - 1;  //getWidth 할때 해도안될까 라는생각
        }
    }
}
