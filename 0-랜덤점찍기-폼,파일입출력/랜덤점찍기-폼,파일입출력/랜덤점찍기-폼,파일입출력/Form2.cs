using System;
using System.Collections;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace 랜덤점찍기_폼_파일입출력
{
    public partial class Form2 : Form
    {
        ArrayList ar;
        string filePath = @"c:\temp\draw.bin";

        public Form2()
        {
            InitializeComponent();
            ar = new ArrayList();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadFromFile();
        }

        private void LoadFromFile()
        {
            ar.Clear();

            if (!File.Exists(filePath))
            {
                MessageBox.Show("저장된 파일이 없습니다.");
                return;
            }

            FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            BinaryReader br = new BinaryReader(fs);
            {
                int count = br.ReadInt32();

                for (int i = 0; i < count; i++)
                {
                    CMyData t = CMyData.Read(br);
                    ar.Add(t);
                }
            }
            fs.Close();
            Invalidate();
        }

        private void Form2_Paint(object sender, PaintEventArgs e)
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
    }
}