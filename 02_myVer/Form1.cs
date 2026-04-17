using System.Collections;

namespace _02_myVer
{
    public partial class Form1 : Form
    {
        ArrayList arrayList;
        LinkedList<ArrayList> linkedList;
        Point p;
        Pen pen = new Pen(Color.Black);
        public Form1()
        {
            linkedList = new LinkedList<ArrayList>();
            this.DoubleBuffered = true;
            InitializeComponent();
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if(e.Button == MouseButtons.Left)
            {
                arrayList = new ArrayList();
                p = new Point(e.X, e.Y);
                arrayList.Add(p);
            }
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            linkedList.AddLast(arrayList);
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if(Capture && e.Button == MouseButtons.Left)
            {
                arrayList.Add(new Point(e.X,e.Y));
                Invalidate();
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            foreach(ArrayList ar in linkedList)
            {
                for(int i = 1; i<ar.Count; i++)
                {
                    e.Graphics.DrawLine(pen, (Point)ar[i - 1], (Point)ar[i]);
                }
            }
            if (arrayList != null)
            {
                for (int i = 1; i < arrayList.Count; i++)
                    e.Graphics.DrawLine(pen, (Point)arrayList[i - 1], (Point)arrayList[i]);
            }
        }
    }
}
