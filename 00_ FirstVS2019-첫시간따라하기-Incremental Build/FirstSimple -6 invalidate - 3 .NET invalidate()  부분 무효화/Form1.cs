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
using System.Runtime.InteropServices;

namespace FirstSimple
{
    public partial class Form1 : Form
    {
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool InvalidateRect(IntPtr hWnd, ref RECT lpRect, bool bErase);

        public ArrayList ar;
        public struct RECT
        {
            public int left, top, right, bottom;
        }
        public Form1()
        {
            InitializeComponent();
            ar = new ArrayList();
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            Random Random = new Random(); // 교재 p.388

            //g라는 Graphics class의 객체를(instance를) 생성한다.
            //Graphics g = new Graphics();

            //if (e.Button== (MouseButtons)1048576)
            if (e.Button== MouseButtons.Left)
            {
                CMyData c = new CMyData(); //
                c.Point = new Point(e.X, e.Y); // 
                c.bColor = Color.FromArgb(Random.Next(256), //0-255
                    Random.Next(256), Random.Next(256)); //r,g,b 255 
                //set
                ar.Add(c);

                //Graphics g = CreateGraphics();  //그리기 도구통 가져오기...

                //SolidBrush brc = new SolidBrush(c.bColor); //get
                //g.DrawRectangle(Pens.Red, e.X, e.Y, 100, 100);
                //g.FillEllipse(brc, e.X, e.Y, 100, 100);

                //Invalidate();
                //InvalidateRect(this.Handle, IntPtr.Zero, false);
                //RECT rect = new RECT { left = e.X, top = e.Y, right = e.X+101, bottom = e.Y+101 };
                //InvalidateRect(this.Handle, ref rect, false);

                Rectangle rc = new Rectangle(e.X, e.Y, 101, 101);
                Invalidate(rc);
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

        public class CMyData // 
        {
            //private Point point;//
            //private Color brushCol;//
           
            public Color bColor { get; set; }//   p.210   Property : 속성...
            
            //{
            //    get { return brushCol; }
            //    set { brushCol = value; }
            //}
            //public Point Point//
            //{
            //    get { return point; }
            //    set { point = value; }
            //}
            public Point Point  { get; set; }  //필드 정의,  property 정의를 한방에 

    }  // end of class CMyData
    }
}
