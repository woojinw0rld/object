using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.IO;
using System.Collections;

namespace 점찍기_저장버튼제거_up에서호출
{
    public partial class Form2 : Form
    {
        ArrayList newarray;
        public Color DialogPenColor { get; set; }
        public Color DialogbColor { get; set; }
        public Form2()
        {
            InitializeComponent();
            
        }

        private void Form2_Paint(object sender, PaintEventArgs e)
        {
            foreach (CMyData c in newarray)
            {
                SolidBrush brc = new SolidBrush(DialogbColor); // brc  P.660
                Pen p = new Pen(DialogPenColor, 4);
                e.Graphics.DrawEllipse(p, c.Point.X, c.Point.Y, 100, 100);
                e.Graphics.FillEllipse(brc, c.Point.X, c.Point.Y, 100, 100);
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            hScrollBar1.Value = DialogPenColor.R;
            hScrollBar2.Value = DialogPenColor.G;
            hScrollBar3.Value = DialogPenColor.B;
            textBox1.Text = DialogPenColor.R.ToString();
            textBox2.Text = DialogPenColor.G.ToString();
            textBox3.Text = DialogPenColor.B.ToString();

            int count = 0;
            FileStream fs = new FileStream(@"c:\temp\Kim.bin", FileMode.Open,
              FileAccess.Read);
            BinaryReader br = new BinaryReader(fs);
            count = br.ReadInt32(); // 바이트-> 'int'로 변환
            newarray = new ArrayList();
            for (int i = 0; i < count; i++)
            {
                //ar.Add(new CMyData(br.ReadInt32(), br.ReadInt32())); // OK
                CMyData t = CMyData.Read(br);  // 이건 책과 동일하게
                newarray.Add(t);

            }
            fs.Close();
            label4.Invalidate();
        }

        private void label4_Paint(object sender, PaintEventArgs e)
        {
            Graphics G = this.CreateGraphics();
            //G.DrawLine(new Pen(DialogPenColor, 4), label4.Left - 30, label4.Top - 30, label4.Right + 30, label4.Bottom + 30);
            G.DrawEllipse(new Pen(DialogPenColor, 4), 446,  254, 80 , 80) ;
            G.FillEllipse(new SolidBrush(DialogbColor), 446, 254, 80, 80 );
            //e.Graphics.DrawLine(new Pen(DialogPenColor, 4), 0, label4.Height / 2,
            //label4.Width, label4.Height / 2);
        }

        private void hScrollBar1_Scroll(object sender, ScrollEventArgs e)
        {
            DialogPenColor = Color.FromArgb(hScrollBar1.Value, hScrollBar2.Value, hScrollBar3.Value);
            DialogbColor = Color.FromArgb(hScrollBar1.Value, hScrollBar2.Value, hScrollBar3.Value);
            textBox1.Text = hScrollBar1.Value.ToString();
            textBox2.Text = hScrollBar2.Value.ToString();
            textBox3.Text = hScrollBar3.Value.ToString();
            label4.Invalidate();
        }
    }
}
