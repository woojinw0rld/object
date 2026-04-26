using System;
using System.Collections;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace 랜덤점찍기_폼_파일입출력
{
    public partial class Form1 : Form
    {
        ArrayList ar;
        CMyData c;

        string filePath = @"c:\temp\draw.bin";

        public Form1()
        {
            ar = new ArrayList();
            InitializeComponent();
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            Random r = new Random();

            c = new CMyData();
            c.shape = r.Next(2);
            c.size = r.Next(40, 90);
            c.Point = new Point(e.X, e.Y);

            if (c.shape == 0)
            {
                c.bColor = Color.Red;
                c.pColor = Color.Blue;
            }
            else
            {
                c.bColor = Color.Blue;
                c.pColor = Color.Red;
            }
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            ar.Add(c);
            Invalidate();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            foreach (CMyData c in ar)
            {
                    Pen p = new Pen(c.pColor, 4);
                    SolidBrush brush = new SolidBrush(c.bColor);
                    
                    if (c.shape == 0)
                    {
                        e.Graphics.DrawEllipse(p, c.Point.X, c.Point.Y, c.size, c.size);
                        e.Graphics.FillEllipse(brush, c.Point.X, c.Point.Y, c.size, c.size);
                    }
                    else
                    {
                        e.Graphics.DrawRectangle(p, c.Point.X, c.Point.Y, c.size, c.size);
                        e.Graphics.FillRectangle(brush, c.Point.X, c.Point.Y, c.size, c.size);
                    }
                
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string folder = Path.GetDirectoryName(filePath);


            FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            BinaryWriter bw = new BinaryWriter(fs);
            
            bw.Write(ar.Count);

            foreach (CMyData c in ar)
            {

              c.Write(bw);
            }
            MessageBox.Show("저장 완료");
            fs.Close();
        }

        private void 대화상자ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 dlg = new Form2();
            dlg.ShowDialog();
            dlg.Dispose();
        }
    }

    public class CMyData
    {
        public Point Point { get; set; }
        public int size { get; set; }
        public int shape { get; set; }
        public Color bColor { get; set; }
        public Color pColor { get; set; }

        public CMyData() { }

        public CMyData(int x, int y, int size, int shape)
        {

            this.Point = new Point(x, y);
            this.size = size;
            this.shape = shape;

            if (shape == 0)
            {
                this.bColor = Color.Red;
                this.pColor = Color.Blue;
            }
            else
            {
                this.bColor = Color.Blue;
                this.pColor = Color.Red;
            }
        }

        public void Write(BinaryWriter bw)
        {
            bw.Write(size);
            bw.Write(shape);
            bw.Write(Point.X);
            bw.Write(Point.Y);
        }

        public static CMyData Read(BinaryReader br)
        {
            int size = br.ReadInt32();
            int shape = br.ReadInt32();
            int x = br.ReadInt32();
            int y = br.ReadInt32();

            return new CMyData(x, y, size, shape);
        }
    }
}