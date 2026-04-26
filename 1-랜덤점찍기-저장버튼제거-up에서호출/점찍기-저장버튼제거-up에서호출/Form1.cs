using System;
using System.Collections;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace 점찍기_저장버튼제거_up에서호출
{
    public partial class Form1 : Form
    {
        public ArrayList ar;
        bool isfag = false;
        Random rnd = new Random();
        CMyData c;
        Color CurentbColor = Color.Red;
        Color CurentpColor = Color.Blue;
        public Form1()
        {
            ar = new ArrayList();
            InitializeComponent();
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            bool flag = e.Button == MouseButtons.Left;
            if (flag)
            {
                c = new CMyData();
                this.isfag = true;
                c.Point = new Point(e.X, e.Y);
                c.bColor = CurentbColor;
                ar.Add(c);
                Invalidate();
            }
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (isfag && e.Button == MouseButtons.Left)
            {
                CMyData c = new CMyData();
                c.Point = new Point(e.X, e.Y);
                c.bColor = CurentbColor;

                ar.Add(c);
                Invalidate();
            }
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            if (isfag)
            {
                try
                {
                    FileStream fs = new FileStream(@"c:\temp\Kim.bin", FileMode.Create, FileAccess.Write);
                    BinaryWriter bw = new BinaryWriter(fs);
                    {
                        bw.Write(ar.Count);
                        foreach (CMyData c in ar)
                        {
                            c.Write(bw);
                        }
                    }
                    fs.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("저장 중 오류: " + ex.Message);
                }

                isfag = false;
                
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Pen Currentpen = new Pen(CurentpColor, 4);
            foreach (CMyData c in ar)
            {
                SolidBrush brc = new SolidBrush(CurentbColor);
                {
                    e.Graphics.DrawEllipse(Currentpen, c.Point.X, c.Point.Y, 100, 100);
                    e.Graphics.FillEllipse(brc, c.Point.X, c.Point.Y, 100, 100);
                }
            }
        }

        private void 대화상자ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 dlg = new Form2();
            dlg.DialogPenColor = CurentpColor;  //set
            dlg.DialogbColor = CurentbColor;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                CurentbColor = dlg.DialogbColor;      //get
                CurentpColor = dlg.DialogPenColor;
            }
            Invalidate();
            dlg.Dispose();
        }

        private void 불러오기ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.InitialDirectory = @"C:\temp";
            openFileDialog1.Title = "파일 불러오기";
            openFileDialog1.Filter = "Bin 파일|*.bin|모든 파일|*.*";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    ArrayList newArray = new ArrayList();

                    FileStream fs = new FileStream(openFileDialog1.FileName, FileMode.Open, FileAccess.Read);
                    BinaryReader br = new BinaryReader(fs);
                    {
                        int count = br.ReadInt32();

                        for (int i = 0; i < count; i++)
                        {
                            CMyData c = CMyData.Read(br);
                            newArray.Add(c);
                        }
                    }

                    ar = newArray;
                    Invalidate();
                }
                catch (FileNotFoundException)
                {
                    MessageBox.Show("지정한 파일이 없습니다.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("불러오기 중 오류: " + ex.Message);
                }
            }
        }
    }

    [Serializable]
    public class CMyData
    {
        public Color bColor { get; set; }
        public Point Point { get; set; }

        public CMyData() { }

        public CMyData(int x, int y, Color z)
        {
            this.Point = new Point(x, y);
            this.bColor = z;
        }

        public void Write(BinaryWriter bw)
        {
            bw.Write(Point.X);
            bw.Write(Point.Y);
            bw.Write(bColor.ToArgb());
        }

        public static CMyData Read(BinaryReader br)
        {
            int x = br.ReadInt32();
            int y = br.ReadInt32();
            Color color = Color.FromArgb(br.ReadInt32());

            return new CMyData(x, y, color);
        }
    }
}