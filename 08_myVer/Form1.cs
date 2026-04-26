using static System.Runtime.InteropServices.JavaScript.JSType;

namespace _08_myVer
{
    public partial class Form1 : Form
    {
        List<MyData> myDataList = new List<MyData>();
        MyData data;
        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if(e.Button == MouseButtons.Left)
            {
                data = new MyData().SetMyData(e);
                myDataList.Add(data);
            }
            else if(e.Button == MouseButtons.Right)
            {
                if (myDataList.Count > 0)
                {
                    myDataList.RemoveAt(myDataList.Count - 1);
                }
            }
            Invalidate();

        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            foreach (var data in myDataList)
            {
                using (SolidBrush brush = new SolidBrush(data.color))
                {
                    e.Graphics.FillEllipse(brush, data.Point.X, data.Point.Y, data.width, data.height);
                }
            }
        }
    }
}

class MyData
{
    public int width { get; set; }
    public int height { get; set; }
    public Point Point { get; set; }
    public Color color { get; set; }
    public MyData() { }
    public MyData SetMyData(MouseEventArgs e)
    {
        int w = Random.Shared.Next(20) + 10;  // 먼저 저장

        return new MyData
        {
            width = w,
            height = w,                       // data.width → w로 참조
            Point = e.Location,
            color = Color.FromArgb(
                Random.Shared.Next(256),
                Random.Shared.Next(256),
                Random.Shared.Next(256))
        };
    }
}
