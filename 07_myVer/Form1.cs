using System.Collections;
using System.Runtime.Serialization.Formatters.Binary;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace _07_myVer
{
    public partial class Form1 : Form
    {
        Point currentP;
        List<myLines> lines = new List<myLines>();
        myLines data;
        bool isMouseDown = false;
        public Form1()
        {
            InitializeComponent();
        }

        private void 대화상자2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            if (form2.ShowDialog() == DialogResult.Yes)
            {
                form2.Dispose();
            }
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                data = new myLines();
                currentP = new Point(e.X, e.Y);
                data.color = Color.Red;
                data.width = 2;
                data.arrayList.Add(currentP);
                isMouseDown = true;
            }
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (isMouseDown && e.Button == MouseButtons.Left)
            {
                Graphics g = CreateGraphics();
                g.DrawLine(new Pen(data.color, data.width), currentP, new Point(e.X, e.Y));
                currentP = new Point(e.X, e.Y);
                data.arrayList.Add(currentP);
            }
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (isMouseDown)
                {
                    lines.Add(data);
                    isMouseDown = false;
                }
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            foreach (var item in lines)
            {
                for (int i = 1; i < item.arrayList.Count; i++)
                {
                    e.Graphics.DrawLine(new Pen(item.color, item.width), (Point)item.arrayList[i - 1], (Point)item.arrayList[i]);
                }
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
#pragma warning disable SYSLIB0011

                    BinaryFormatter bf = new BinaryFormatter();
                    lines.Clear();
                    lines = (List<myLines>)bf.Deserialize(fs);
                    fs.Close();
                    Invalidate();
                }
                catch (FileNotFoundException)
                {
                    MessageBox.Show("지정한 파일이 없습니다.");
                }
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
                bf.Serialize(fs, lines);
                fs.Close();
            }
            
        }
    }

}
[Serializable]
class myLines
{
    public ArrayList arrayList { get; set; }
    public myLines()
    {
        arrayList = new ArrayList();
    }
    public Color color { get; set; }
    public int width { get; set; }
}
