using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proje
{
    public partial class SekilCizme : Form
    {
        private string sekilTuru;
        private double kenar1;
        private double kenar2;
        private double aci;
        public SekilCizme(string sekilTuru, double kenar1, double kenar2 = 0, double aci = 0)
        {
            InitializeComponent();
            this.sekilTuru = sekilTuru;
            this.kenar1 = kenar1;
            this.kenar2 = kenar2;
            this.aci = aci;
            this.DoubleBuffered = true;
        }

        private void SekilCizim(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Pen kalem = new Pen(Color.Black, 2);

            switch (sekilTuru)
            {
                case "Dikdörtgen":
                    g.DrawRectangle(kalem, 100f, 100f, (float)kenar1, (float)kenar2);
                    break;
                case "Daire":
                    float cap = (float)kenar1; 
                    float aciDegeri = (float)aci; 
                    float x = 100;
                    float y = 100;
                    float genislik = cap;
                    float yukseklik = cap;

                    using (Pen cerceve = new Pen(Color.Black, 2))
                    using (SolidBrush fırça = new SolidBrush(Color.LightBlue))
                    {
                        g.FillPie(fırça, x, y, genislik, yukseklik, 0, aciDegeri);

                        g.DrawPie(cerceve, x, y, genislik, yukseklik, 0, aciDegeri);
                    }
                    break;

                case "Eşkenar Üçgen":
                    Point p1 = new Point(100 + (int)kenar1 / 2, 100);
                    Point p2 = new Point(100, 100 + (int)kenar1);
                    Point p3 = new Point(100 + (int)kenar1, 100 + (int)kenar1);

                    g.DrawPolygon(kalem, new Point[] { p1, p2, p3 });
                    break;
            }
        }
        private void SekilCizme_Load(object sender, EventArgs e)
        {
            this.Paint += SekilCizim;
        }
    }
}
