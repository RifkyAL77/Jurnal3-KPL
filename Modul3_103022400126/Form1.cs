using System.Data.SqlTypes;
using System.Security.Policy;

namespace Modul3_103022400126
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null && comboBox2.SelectedItem == null)
            {
            MessageBox.Show("“Pilih satuan terlebih dahulu", "peringatan", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            
            if (string.IsNullOrWhiteSpace(textBox1.Text) || !double.TryParse(textBox1.Text, out double nilaiAwal))
            {
                MessageBox.Show("Masukkan angka yang valid!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string satuanAwal = comboBox1.SelectedItem != null ? comboBox1.SelectedItem.ToString() : "";
            string satuanAkhir = comboBox2.SelectedItem != null ? comboBox2.SelectedItem.ToString() : "";

            double suhuCelcius = 0;
            double hasil = 0;

            switch (satuanAwal)
            {
                case "Celcius": suhuCelcius = nilaiAwal; break;
                case "Fahrenheit": suhuCelcius = (nilaiAwal - 32) * 5.0 / 9.0; break;
                case "Kelvin": suhuCelcius = nilaiAwal - 273.15; break;
                case "Reamur": suhuCelcius = nilaiAwal * 5.0 / 4.0; break;
            }

            switch (satuanAkhir)
            {
                case "Celcius": hasil = suhuCelcius; break;
                case "Fahrenheit": hasil = (suhuCelcius * 9.0 / 5.0) + 32; break;
                case "Kelvin": hasil = suhuCelcius + 273.15; break;
                case "Reamur": hasil = suhuCelcius * 4.0 / 5.0; break;
            }
            textBox2.Text = Math.Round(hasil, 2).ToString();       }
    }
}
