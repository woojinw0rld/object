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

using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace 점찍기_Color_Dialog애서불러오기
{
    public partial class Form1 : Form
    {
        public ArrayList ar;
        public CMyData olddata;
        private bool checkButtonDown = false;
        public Form1()
        {
            InitializeComponent();
            ar = new ArrayList();
            olddata = new CMyData();
        }



        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            Graphics g = CreateGraphics();

            if (e.Button == MouseButtons.Left)
            {
                CMyData c = new CMyData();
                c.Point = new Point(e.X, e.Y);
                ar.Add(c);

                //SolidBrush brc = new SolidBrush(Color.Red); 
                //Pen p = new Pen(Color.Red);
                g.DrawEllipse(Pens.Red, e.X, e.Y, 26, 26);
                g.FillEllipse(Brushes.Blue, e.X, e.Y, 26, 26);


            }
        }
        private void Form1_Paint(object sender, PaintEventArgs e)
        {   if(checkButtonDown==true)
            {

                checkButtonDown = false;
            }
            else
            {
                foreach (CMyData c in ar)
                {
                    //SolidBrush brc = new SolidBrush(Color.Red); 
                    //Pen p = new Pen(Color.Red);
                    e.Graphics.DrawEllipse(Pens.Red, c.Point.X, c.Point.Y, 26, 26);
                    e.Graphics.FillEllipse(Brushes.Blue, c.Point.X, c.Point.Y, 26, 26);
                }
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            FileStream fs = new FileStream(@"c:\temp\draw.bin", FileMode.Create,
             FileAccess.Write);
            BinaryFormatter bw = new BinaryFormatter();
            bw.Serialize(fs, ar);
            //BinaryWriter bw = new BinaryWriter(fs);
            //bw.Write(ar.Count);//현재 ar ArrayList에 저장된 CMyData 요소 수
            //foreach (CMyData c in ar)
            //{
            //    c.Write(bw); // 현재 ar의 Cmydata 객체의 x,y좌표 저장
            //}
            
            fs.Close();
        }
        private void 대화상자ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 dlg = new Form2();
            dlg.ar = ar;
            
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                
            }
            dlg.Dispose();
        }

        private void 새파일ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            checkButtonDown = true;
            Invalidate();
        }
    }
    [Serializable]
    public class CMyData
    {
        public Point Point { get; set; }
        public CMyData() { }
        public CMyData(int x, int y)
        {
            this.Point = new Point(x, y);
        }

        public void Write(BinaryWriter bw)
        {
            bw.Write(Point.X);
            bw.Write(Point.Y);
        }
        public static CMyData Read(BinaryReader br)
        {
            return new CMyData(br.ReadInt32(), br.ReadInt32());
        }
    }
}
