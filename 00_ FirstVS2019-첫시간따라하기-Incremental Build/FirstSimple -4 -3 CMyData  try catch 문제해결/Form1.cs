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

namespace FirstSimple
{
    public partial class Form1 : Form
    {
        public ArrayList ar;
        public Form1()
        {
            InitializeComponent();
            ar = new ArrayList();
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                try
                {
                    Random random = new Random();
                    CMyData c = new CMyData();

                    
                    c.Point = new Point(e.X, e.Y);
                    // 여기서 값이 200을 넘으면 즉시 catch 블록으로 바로 점프
                    // 중요 : 아래의 문장을 실행하지 않는다 --> ar.Add(c); 가 실행 되지 않는다

                    c.bColor = Color.FromArgb(random.Next(256), random.Next(256), random.Next(256));

                    ar.Add(c);

                    // 화면 갱신
                    this.Invalidate();
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    // 예외 메시지를 사용자에게 보여줌
                    MessageBox.Show(ex.Message, "범위 초과 오류", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    // 그 외 예상치 못한 모든 에러 처리
                    MessageBox.Show("알 수 없는 오류가 발생했습니다: " + ex.Message);
                }
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            foreach(CMyData c in ar)
            {
                SolidBrush brc = new SolidBrush(c.bColor); // brc  P.660
                e.Graphics.DrawRectangle(Pens.Red, c.Point.X, c.Point.Y, 100, 100);
                e.Graphics.FillEllipse(brc, c.Point.X, c.Point.Y, 100, 100);
            }
        }

        public class CMyData // p.210 
        {
            //public Point Point;//
            private Point point;//
            private Color brushCol;//

            public Point Point
            {
                get { return point; }
                set
                {
                    // 800을 초과하면 예외를 던짐 (throw)
                    if (value.X > 800 || value.Y > 800)
                    {
                        throw new ArgumentOutOfRangeException("Point", "좌표값이 800을 초과하여 저장할 수 없습니다.");
                    }
                    point = value;
                }
            }

            public Color bColor//      Property : 속성...
            {
                get { return brushCol; }
                set { brushCol = value; }
            }

        }  // end of class CMyData
    }
}
