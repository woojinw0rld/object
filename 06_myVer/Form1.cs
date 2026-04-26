using System.Runtime.Serialization.Formatters.Binary;

namespace _06_myVer
{
    public partial class Form1 : Form
    {
        List<MyData> myDatas;
        public Form1()
        {
            InitializeComponent();
            myDatas = new List<MyData>();
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                myDatas.Add(new MyData(e.Location));
                Invalidate();
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            foreach (var data in myDatas)
            {
                e.Graphics.DrawEllipse(Pens.Black, data.point.X, data.point.Y, data.getWidth(), data.getHeight());
                e.Graphics.FillEllipse(Brushes.Red, data.point.X, data.point.Y, data.getWidth(), data.getHeight());
            }
        }

        private void button1_Click(object sender, EventArgs e)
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

        private void button2_Click(object sender, EventArgs e)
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
    }
    [Serializable]
    class MyData
    {
        private int width;
        private int height;
        public int getWidth() { return width; } 
        public int getHeight() { return height; }
        public Point point { get; set; }
        public MyData(Point p)
        {
            width = 10;
            height = 10;
            point = p;
        }
    }
}
