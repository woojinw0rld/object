using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FirstSimple
{
    public partial class Form1 : Form
    {
        int[] x = new int[100];
        int[] y = new int[100];
        int count = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {

            //g라는 Graphics class의 객체를(instance를) 생성한다.
            //Graphics g = new Graphics();

            //if (e.Button== (MouseButtons)1048576)
            if (e.Button== MouseButtons.Left)
            {
                Graphics g = CreateGraphics();  //그리기 도구통 가져오기...
                g.DrawRectangle(Pens.Red, e.X, e.Y, 100, 100);
                g.FillEllipse(Brushes.Blue, e.X, e.Y, 100, 100);

                x[count] = e.X;
                y[count] = e.Y;
                count++;
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            for (int i = 0; i < count; i++)
            {
                Graphics G = e.Graphics;
                G.DrawEllipse(Pens.Red, x[i], y[i], 50, 50);
                e.Graphics.FillEllipse(Brushes.Blue, x[i], y[i], 50, 50);
            }
        }
    }
}
