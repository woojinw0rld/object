using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace _07_myVer
{
    public partial class Form2 : Form
    {
        List<myLines> myDatas = new List<myLines>();
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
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
                    myDatas.Clear();
                    myDatas = (List<myLines>)bf.Deserialize(fs);
                    fs.Close();
                    Invalidate();
                }
                catch (FileNotFoundException)
                {
                    MessageBox.Show("지정한 파일이 없습니다.");
                }
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void Form2_Paint(object sender, PaintEventArgs e)
        {
            foreach (var item in myDatas)
            {
                for (int i = 1; i < item.arrayList.Count; i++)
                {
                    e.Graphics.DrawLine(new Pen(item.color, item.width), (Point)item.arrayList[i - 1], (Point)item.arrayList[i]);
                }
            }
        }
    }
}
