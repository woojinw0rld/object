using System.Collections;

namespace _03_myVer
{
    public partial class Form1 : Form
    {
        class CMyData
        {
            public Color Color { get; set; }
            public int width { get; set; }
            public List<Point> Points { get; set; }
            public CMyData()
            {
                Points = new List<Point>();
            }

        }
        private LinkedList<CMyData> linkedList;
        private Color currentColor = Color.Black;
        private int currentWidth = 1;
        private CMyData cMydata;
        private int startX, startY;


        public Form1()
        {
            InitializeComponent();
            linkedList = new LinkedList<CMyData>();
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                startX = e.X;
                startY = e.Y;
                cMydata = new CMyData();
                cMydata.Color = currentColor;
                cMydata.width = currentWidth;
                cMydata.Points.Add(new Point(startX, startY));
            }
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Graphics g = CreateGraphics();
                g.DrawLine(new Pen(cMydata.Color, cMydata.width), startX, startY, e.X, e.Y);
                startX = e.X;
                startY = e.Y;
                cMydata.Points.Add(new Point(startX, startY));
            }
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            linkedList.AddLast(cMydata);
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            foreach (var data in linkedList)
            {
                for (int i = 1; i < data.Points.Count; i++)
                {
                    e.Graphics.DrawLine(new Pen(data.Color, data.width), data.Points[i - 1], data.Points[i]);
                }
            }
        }

        private void blackToolStripMenuItem_Click(object sender, EventArgs e)
        {
            currentColor = Color.Black;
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

        private void changeColorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            blackToolStripMenuItem.Checked = currentColor == Color.Black;
            redToolStripMenuItem.Checked = currentColor == Color.Red;
            blueToolStripMenuItem.Checked = currentColor == Color.Blue;
            greenToolStripMenuItem.Checked = currentColor == Color.Green;
        }

        private void messageBoxToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 messageBox = new Form2();
            messageBox.setColor = currentColor;
            messageBox.setWidth = currentWidth;
            if(messageBox.ShowDialog() == DialogResult.Yes)
            {
                currentColor = messageBox.setColor;
                currentWidth = messageBox.setWidth;
            }
            messageBox.Dispose();
        }
    }
}
