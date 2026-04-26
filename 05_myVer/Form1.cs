using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;
using System.IO;

namespace _05_myVer
{
    public partial class Form1 : Form
    {
        
        MyData data;
        List<MyData> myDatas;
        Point currentP;
        bool isMouseDown = false;
        public Form1()
        {
            InitializeComponent();
            myDatas = new List<MyData>();
        }

        private void 저장ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            saveFileDialog1.InitialDirectory = @"D:\01_school";
            saveFileDialog1.Title = "파일 저장하기";
            saveFileDialog1.Filter = "Bin 파일|*.bin|모든 파일|*.*";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                FileStream fs = new FileStream(saveFileDialog1.FileName, FileMode.Create, FileAccess.Write);
                #pragma warning disable SYSLIB0011
                BinaryFormatter bf = new BinaryFormatter();
                #pragma warning disable SYSLIB0011
                bf.Serialize(fs, myDatas);
                fs.Close();
            }
        }

        private void 불러오기ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.InitialDirectory = @"D:\01_school";
            openFileDialog1.Title = "파일 불러오기";
            openFileDialog1.Filter = "Bin 파일|*.bin|모든 파일|*.*";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    FileStream fs = new FileStream(openFileDialog1.FileName, FileMode.Open, FileAccess.Read);
                    BinaryFormatter bf = new BinaryFormatter();
                    myDatas.Clear();
                    myDatas = (List<MyData>)bf.Deserialize(fs);
                    fs.Close();
                    Invalidate();
                }
                catch (FileNotFoundException)
                {
                    MessageBox.Show("지정한 파일이 없습니다.");
                }
            }
        }
        

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                data = new MyData();
                currentP = new Point(e.X, e.Y);
                data.points.Add(currentP);
                isMouseDown = true;
            }
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Graphics g = CreateGraphics();
                g.DrawLine(Pens.Black, currentP, new Point(e.X, e.Y));
                currentP = new Point(e.X, e.Y);
                data.points.Add(currentP);
            }
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (isMouseDown)
                {
                    myDatas.Add(data);
                    isMouseDown = false;
                }
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            foreach(var item in myDatas)
            {
                for(int i = 1; i<item.points.Count(); i++)
                {
                    e.Graphics.DrawLine(Pens.Black, item.points[i-1], item.points[i]);
                }
            }
        }
    }
    [Serializable]
    class MyData
    {
        public List<Point> points { get; set; }
        public Color color { get; set; }
        public MyData()
        {
            points = new List<Point>();
        }
    }
}
