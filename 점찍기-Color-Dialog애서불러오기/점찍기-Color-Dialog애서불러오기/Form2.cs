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
    public partial class Form2 : Form
    {
        public ArrayList array { get; set; }
        public ArrayList ar;
        bool isfalg=false;
        public Form2()
        {
            InitializeComponent();
            array = new ArrayList();
            ar = new ArrayList();
        }

        private void Form2_Paint(object sender, PaintEventArgs e)
        {
            
            if(isfalg==true)
            {
                foreach (CMyData c in ar)
                {
                    //SolidBrush brc = new SolidBrush(Color.Red); 
                    //Pen p = new Pen(Color.Red);
                    e.Graphics.DrawEllipse(Pens.Red, c.Point.X, c.Point.Y, 26, 26);
                    e.Graphics.FillEllipse(Brushes.Blue, c.Point.X, c.Point.Y, 26, 26);
                }
            }
            isfalg = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            isfalg = true;
            //int count = 0;
            FileStream fs = new FileStream(@"c:\temp\draw.bin", FileMode.Open,
                FileAccess.Read);
            //BinaryReader br = new BinaryReader(fs);
            BinaryFormatter br = new BinaryFormatter();
            array = ((ArrayList)br.Deserialize(fs));
            //count = br.ReadInt32();     
            ar = array;
            //for (int i = 0; i < array.Count; i++)
            //{
            //    ar.Add(new CMyData(br.ReadInt32(), br.ReadInt32())); // OK
            //    array = ar;
            //    CMyData t = CMyData.Read(br);  // 이건 책과 동일하게
            //    ar.Add(t);

            //}

            Invalidate();
            fs.Close();
        }

        private void 새파일ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            isfalg = true;
            Invalidate();
        }
    }
}
