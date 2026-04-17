using System.Collections;

namespace _04_myVer
{

    public partial class Form1 : Form
    {

        LinkedList<myLines> linkedLines;
        myLines myLines;
        Color currentColor;
        int currentWidth;
        Point startP;
        public Form1()
        {
            InitializeComponent();
            linkedLines = new LinkedList<myLines>();
            currentColor = Color.Black;
            currentWidth = 2;
        }


        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (MouseButtons.Left == e.Button)
            {
                myLines = new myLines();
                startP = new Point(e.X, e.Y);
                myLines.arrayList.Add(startP);
                myLines.color = currentColor;
                myLines.width = currentWidth;
            }
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (MouseButtons.Left == e.Button)
            {
                Graphics g = CreateGraphics();
                g.DrawLine(new Pen(myLines.color, myLines.width), startP, new Point(e.X, e.Y));
                startP = new Point(e.X, e.Y);
                myLines.arrayList.Add(startP);
            }
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            linkedLines.AddLast(myLines);
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            foreach (var item in linkedLines)
            {
                for (int i = 1; i < item.arrayList.Count; i++)
                {
                    e.Graphics.DrawLine(new Pen(item.color, item.width), (Point)item.arrayList[i - 1], (Point)item.arrayList[i]);
                }
            }
        }

        private void redToolStripMenuItem_Click(object sender, EventArgs e)
        {
            currentColor = Color.Red;
        }

        private void blueToolStripMenuItem_Click(object sender, EventArgs e)
        {
            currentColor = Color.Blue;
        }

        private void greenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            currentColor = Color.Green;
        }

        private void blackToolStripMenuItem_Click(object sender, EventArgs e)
        {
            currentColor = Color.Black;
        }

        private void setColorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            blackToolStripMenuItem.Checked = currentColor == Color.Black;
            redToolStripMenuItem.Checked = currentColor == Color.Red;
            blueToolStripMenuItem.Checked = currentColor == Color.Blue;
            greenToolStripMenuItem.Checked = currentColor == Color.Green;
        }

        private void messageBoxToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.myColor = currentColor;
            form2.myWidth = currentWidth;
            if (form2.ShowDialog() == DialogResult.Yes)
            {
                currentWidth = form2.myWidth;
                currentColor = form2.myColor;
            }
        }
    }
}
class myLines
{
    public ArrayList arrayList { get; set; }
    public myLines()
    {
        arrayList = new ArrayList();
    }
    public Color color { get; set; }
    public int width { get; set; }
}

