using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Collections;

namespace FirstSimple
{
    public partial class Form1 : Form
    {
        public ArrayList ar;
        public Form1()
        {
            InitializeComponent();
            ar = new ArrayList();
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

                ar.Add(new Point(e.X, e.Y));
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            foreach(Point c in ar)
            {
                e.Graphics.DrawRectangle(Pens.Red, c.X, c.Y, 100, 100);
                e.Graphics.FillEllipse(Brushes.Blue, c.X, c.Y, 100, 100);
            }
        }
    }
}
