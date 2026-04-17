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
            Random Random = new Random(); // 

            //g라는 Graphics class의 객체를(instance를) 생성한다.
            //Graphics g = new Graphics();

            //if (e.Button== (MouseButtons)1048576)
            if (e.Button== MouseButtons.Left)
            {
                CMyData c = new CMyData(); //
                c.Point = new Point(e.X, e.Y); // 
                c.bColor = Color.FromArgb(Random.Next(256), 
                    Random.Next(256), Random.Next(256)); //r,g,b 255 

                ar.Add(c);

                Graphics g = CreateGraphics();  //그리기 도구통 가져오기...

                SolidBrush brc = new SolidBrush(c.bColor);
                g.DrawRectangle(Pens.Red, e.X, e.Y, 100, 100);
                g.FillEllipse(brc, e.X, e.Y, 100, 100);
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            foreach(CMyData c in ar)
            {
                SolidBrush brc = new SolidBrush(c.bColor); // brc  P.660
                e.Graphics.DrawRectangle(Pens.Red, c.Point.X, c.Point.Y, 100, 100);
                e.Graphics.FillEllipse(brc, c.Point.X, c.Point.Y, 100, 100);
            }
        }

        public class CMyData // p.210 
        {
            public Point Point;//
            //private Point point;//
            private Color brushCol;//

            //public Point Point//
            //{
            //    get { return point; }
            //    set { point = value; }
            //}

            public Color bColor//      Property : 속성...
            {
                get { return brushCol; }
                set { brushCol = value; }
            }

        }  // end of class CMyData
    }
}
