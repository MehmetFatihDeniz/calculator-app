using System.Data;

namespace PROJE_1_HESAP_MAKİNESİ
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            richTextBox1.AppendText("1");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            richTextBox1.AppendText("2");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            richTextBox1.AppendText("3");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            richTextBox1.AppendText("4");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            richTextBox1.AppendText("5");
        }

        private void button6_Click(object sender, EventArgs e)
        {
            richTextBox1.AppendText("6");
        }

        private void button7_Click(object sender, EventArgs e)
        {
            richTextBox1.AppendText("7");
        }

        private void button8_Click(object sender, EventArgs e)
        {
            richTextBox1.AppendText("8");
        }

        private void button9_Click(object sender, EventArgs e)
        {
            richTextBox1.AppendText("9");
        }

        private void button0_Click(object sender, EventArgs e)
        {
            richTextBox1.AppendText("0");
        }

        private void button00_Click(object sender, EventArgs e)
        {
            richTextBox1.AppendText("00");
        }

        private void buttonVirgul_Click(object sender, EventArgs e)
        {
            richTextBox1.AppendText(".");
        }

        private void buttonArti_Click(object sender, EventArgs e)
        {
            richTextBox1.AppendText("+");
        }

        private void buttonEsittir_Click(object sender, EventArgs e)
        {
            richTextBox2.Text = "SONUÇ: ";
            try
            {
                string islem = richTextBox1.Text;
                var sonuc = new DataTable().Compute(islem, null);   //İşlemin hesaplandığı yer.
                richTextBox2.AppendText(sonuc.ToString());          

            }
            catch (Exception)
            {

                MessageBox.Show("Hatalı giriş yaptınız..!");
            }
        }

        private void buttonEksi_Click(object sender, EventArgs e)
        {
            richTextBox1.AppendText("-");
        }

        private void buttonCarpma_Click(object sender, EventArgs e)
        {
            richTextBox1.AppendText("*");
        }

        private void buttonBolme_Click(object sender, EventArgs e)
        {
            richTextBox1.AppendText("/");
        }

        private void buttonYuzde_Click(object sender, EventArgs e)
        {
            richTextBox1.AppendText("%");
        }

        private void buttonAC_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            richTextBox2.Text = "SONUÇ: ";

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            richTextBox1.Enabled = false;
            richTextBox2.Enabled = false;
            richTextBox2.Text = "SONUÇ: ";
        }

        private void buttonC_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text.Length > 0)
            {
                richTextBox1.Select(richTextBox1.Text.Length - 1, 1);   //Son karakteri seç.
                richTextBox1.SelectedText = "";     //Seçilen karakteri sil.
            }
        }
    }
}
