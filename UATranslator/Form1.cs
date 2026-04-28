using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace UATranslator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            if (!File.Exists(Path.Combine(Environment.CurrentDirectory, @"data", @"api_key.txt")))
            {
                MessageBox.Show("api_key.txt nebyl nalezen. Ujistěte se, že je umístěn ve složce data");
            }

            textBox2.Text = File.ReadAllText(Path.Combine(Environment.CurrentDirectory, @"data" ,@"api_key.txt"));
            comboBox1.SelectedIndex = 0;

            UpdateUsage();
        }

        public async void UpdateUsage()
        {
            var percentage = await Translator.GetUsagePercentage(textBox2.Text);
            label5.Text = percentage;
            label5.Visible = true;
        }

        public void UpdateStatus(int currentIndex, int maxIndex)
        {
            label1.Text = $"Přeloženo {currentIndex} z {maxIndex}";
        }

        public static string GetStateShortcut(string state)
        {
            return state switch
            {
                "Čeština" => "cs",
                "Slovenština" => "sk",
                "Ruština" => "ru",
                "Rumunština" => "ro",
                "Maďarština" => "hu",
                "Bulharština" => "bg",
                "Polština" => "pl",
                "Slovinština" => "sl",
                "Němčina" => "de",
                "Italština" => "it",
                "Španělština" => "sp",
                "Holandština" => "nl",
                "Řečtina" => "gr",
                "Francouzština" => "fr",
                "Angličtina" => "en",
                "Litevština" => "lt",
                "Lotyština" => "lv",
                "Estonština" => "et",
                _ => "cs",
            };
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            if (!File.Exists(textBox1.Text))
            {
                MessageBox.Show("Vybraný soubor neexistuje!");
                return;
            }

            if (IsFileLocked(new FileInfo(textBox1.Text)))
            {
                MessageBox.Show("Vybraný soubor je otevřen v jiném programu!");
                return;
            }

            label1.Visible = true;

            using (var worker = new Worker(GetStateShortcut(comboBox1.Text)))
            {
                await worker.Work(textBox1.Text, this);
            }

            UpdateUsage();
        }

        private bool IsFileLocked(FileInfo file)
        {
            try
            {
                using FileStream stream = file.Open(FileMode.Open, FileAccess.Read, FileShare.None);
                stream.Close();
            }
            catch (IOException)
            {
                return true;
            }

            //file is not locked
            return false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox2.ReadOnly == true)
            {
                textBox2.ReadOnly = false;
                button3.Text = "Uložit";
                UpdateUsage();
            }
            else
            {
                File.WriteAllText(Path.Combine(Environment.CurrentDirectory, @"data", "api_key.txt"), textBox2.Text);
                textBox2.ReadOnly = true;
                button3.Text = "Upravit";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "xlsx Files (*.xlsx)|*.xlsx|All Files (*.*)|*.*";
            openFileDialog1.FilterIndex = 1;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                textBox1.Text = openFileDialog1.FileName;
            }
        }
    }
}
