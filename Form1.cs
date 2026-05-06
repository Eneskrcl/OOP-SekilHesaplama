using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Proje.Form1;

namespace Proje
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            tabPage1.Text = "Ana Menü";
            tabPage2.Text = "Analiz Sonuçları";
            notifyIcon1.Visible = true;
            notifyIcon1.BalloonTipTitle = "Başlatıldı";
            notifyIcon1.BalloonTipText = "Program başarıyla başlatıldı.";
            notifyIcon1.ShowBalloonTip(1);
            label5En.Visible = false;
            labelAci.Visible = false;
            labelCap.Visible = false;
            labelGenislik.Visible = false;
            labelKenar.Visible = false;
            text1.Visible = false;
            text2.Visible = false;

            comboBox2.DataSource = Enum.GetValues(typeof(Renk));
        }
        public enum Renk
        {
            Mavi,
            Kırmızı,
            Siyah
        }
        public abstract class Sekil
        {
            public Sekil() { }
            public Sekil(double id, string name, Renk rengi)
            {
                Id = id; 
                Name = name;
                renk = rengi;
            }

            public double Id { get; set; }
            public string Name { get; set; }
            public Renk renk { get; set; }

            public abstract double AlanHesabi();
            public abstract double CevreHesabi();

            public virtual string BilgiYazdir()
            {
                return $"ID: {Id}, Ad: {Name}, Renk: {renk}";
            }
            
        }

        public class Dikdortgen : Sekil
        {
            public Dikdortgen(double id, Renk rengi, string name, double genislik, double en)
            {
                Id = id;
                Name = name;
                renk = rengi;
                Genislik = genislik;
                En = en;
            }
            public double Genislik { get; set; }
            public double En {  get; set; }
            public override double AlanHesabi()
            {
                return Genislik * En;
            }
            public override double CevreHesabi()
            {
                return (Genislik + En) * 2;
            }
            public override string BilgiYazdir()
            {
                return base.BilgiYazdir()+ $" Genişlik: {Genislik}, En: {En}, Alan: {AlanHesabi()}, Çevre: {CevreHesabi()}";
            }
        }
        public class EskenarUcgen : Sekil
        {
            public EskenarUcgen(double id, Renk rengi, string name,double Kenar)
            {
                Id = id;
                Name = name;
                renk = rengi;
                kenar = Kenar;
            }
            public double kenar {  get; set; }
            public override double AlanHesabi()
            {
                return (Math.Pow(kenar,2) * Math.Sqrt(3)) / 4;
            }
            public override double CevreHesabi()
            {
                return kenar * 3;
            }
            public override string BilgiYazdir()
            {
                return base.BilgiYazdir() + $"Kenar: {kenar}, Alan: {AlanHesabi()}, Çevre: {CevreHesabi()}";
            }
        }
        public class Daire : Sekil
        {
            public double Cap { get; set; }
            public double Aci { get; set; }

            public Daire(double id, Renk rengi, string name, double cap, double aci)
            {
                Id = id;
                Name = name;
                renk = rengi;
                Cap = cap;
                Aci = aci;
            }
            public override double AlanHesabi()
            {
                return (Math.PI * Math.Pow(Cap / 2, 2)) * (Aci / 360);
            }
            public override double CevreHesabi()
            {
                return (Math.PI * Cap) * (Aci / 360);
            }
            public override string BilgiYazdir()
            {
                return base.BilgiYazdir() + $"Çap: {Cap}, Açı: {Aci}, Alan: {AlanHesabi()}, Çevre: {CevreHesabi()}";
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            label5En.Visible = false;
            labelAci.Visible = false;
            labelCap.Visible = false;
            labelGenislik.Visible = false;
            labelKenar.Visible = false;
            text1.Visible = false;
            text2.Visible = false;

            string secilen = comboBox1.SelectedItem.ToString(); 

            if (secilen == "Dikdörtgen")
            {
                labelGenislik.Visible = true;
                label5En.Visible = true;
                text1.Visible = true;
                text2.Visible = true;
            }
            else if(secilen == "Daire")
            {
                labelCap.Visible = true;
                labelAci.Visible = true;
                text1.Visible = true;
                text2.Visible = true;
            }
            else if (secilen == "Eşkenar Üçgen")
            {
                labelKenar.Visible = true;
                text1.Visible = true;
                
            }
            
            
        }
        List<string> analiz = new List<string>();
        private void button1_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 1;
            notifyIcon1.Visible = true;
            notifyIcon1.BalloonTipTitle = "Hesaplandı";
            notifyIcon1.BalloonTipText = "Hesaplama işlemi başarı ile yapıldı.";
            notifyIcon1.ShowBalloonTip(1);
            Renk secilenRenk = (Renk)comboBox2.SelectedItem;
            string secilen = comboBox1.SelectedItem.ToString();
            if (secilen == "Dikdörtgen")
            {
                Dikdortgen dikdortgen = new Dikdortgen(double.Parse(textID.Text),secilenRenk ,textAd.Text,double.Parse(text1.Text),double.Parse(text2.Text));
                string bilgi = dikdortgen.BilgiYazdir();
                analiz.Add(bilgi);
                textBox1.Text = string.Join("\r\n\r\n",analiz);

                text1.Clear();
                text2.Clear();
                textAd.Clear();
                textID.Clear();
            }
            else if (secilen == "Daire")
            {
                Daire daire = new Daire(double.Parse(textID.Text), secilenRenk, textAd.Text, double.Parse(text1.Text), double.Parse(text2.Text));
                string bilgi = daire.BilgiYazdir();
                analiz.Add(bilgi);
                textBox1.Text = string.Join("\r\n\r\n", analiz);

                text1.Clear();
                text2.Clear();
                textAd.Clear();
                textID.Clear();
            }
            else if (secilen == "Eşkenar Üçgen")
            {
                EskenarUcgen ucgen = new EskenarUcgen(double.Parse(textID.Text), secilenRenk, textAd.Text, double.Parse(text1.Text));
                string bilgi = ucgen.BilgiYazdir();
                analiz.Add(bilgi);
                textBox1.Text = string.Join("\r\n\r\n", analiz);

                text1.Clear();
                textAd.Clear();
                textID.Clear();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex < tabControl1.TabPages.Count - 1)
                tabControl1.SelectedIndex++;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex > 0)
                tabControl1.SelectedIndex--;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            notifyIcon1.Visible = true;
            notifyIcon1.BalloonTipTitle = "Temizlendi";
            notifyIcon1.BalloonTipText = "Temizleme işlemi başarı ile yapıldı.";
            notifyIcon1.ShowBalloonTip(1);
            textBox1.Clear();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }
    }
}
