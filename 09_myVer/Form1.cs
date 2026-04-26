namespace _09_myVer
{
    public partial class Form1 : Form
    {
        MyData data;
        bool isDown = false;
        List<MyData> myDataList = new List<MyData>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (!isDown)
                {
                    data = new MyData();
                    data.points.AddLast(e.Location);
                    isDown = true;
                }
                else
                {
                    data.points.AddLast(e.Location);
                    myDataList.Add(data);
                    isDown = false;
                    Invalidate();
                }
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            foreach(var item in myDataList)
            {
                if (item.points.Count > 1)
                {
                    e.Graphics.DrawLines(Pens.Black, item.points.ToArray());
                }
            }
        }
    }
}
class MyData
{
    public LinkedList<Point> points { get; set; }
    public MyData() { points = new LinkedList<Point>(); }
}