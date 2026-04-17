using System.Collections;

namespace _01_myVer
{
    public partial class Form1 : Form
    {
        ArrayList ar;

        public Form1()
        {
            ar = new ArrayList();
            InitializeComponent();
        }
        

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            Random random = new Random();
            if (e.Button == MouseButtons.Left)
            {
                MyEllipse myEllipse = new MyEllipse();
                myEllipse.StartP = new Point(e.X, e.Y);
                myEllipse.EndP = new Point(random.Next(100) + 10, random.Next(100) + 10);
                myEllipse.MyColor = Color.FromArgb(random.Next(255), random.Next(255), random.Next(255));
                ar.Add(myEllipse);
                Rectangle rc = new Rectangle(myEllipse.StartP.X, myEllipse.StartP.Y, myEllipse.EndP.X, myEllipse.EndP.Y);
                Invalidate(rc);
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            foreach (MyEllipse myE in ar){
                e.Graphics.DrawEllipse(myE.MyPen, myE.StartP.X, myE.StartP.Y, myE.EndP.X, myE.EndP.Y);
                e.Graphics.FillEllipse(myE.MyBrush, myE.StartP.X, myE.StartP.Y, myE.EndP.X, myE.EndP.Y);
            }
        }
        public class MyEllipse
        {
            public Point StartP { get; set; }
            public Point EndP { get; set; }

            private Color myColor;
            public Color MyColor
            {
                get { return myColor; }
                set
                {
                    myColor = value;
                    MyPen = new Pen(myColor);
                    MyBrush = new SolidBrush(myColor);
                }
            }

            public Pen MyPen { get; private set; }
            public SolidBrush MyBrush { get; private set; }

        }


    }
}
