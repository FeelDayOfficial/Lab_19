using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Lab_19
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonCount_Click(object sender, EventArgs e)
        {
            string text = textBoxInput.Text.ToLower();

            if (string.IsNullOrWhiteSpace(text))
            {
                MessageBox.Show("Введіть рядок!");
                return;
            }

            char[] vowels =
            {
                'а','е','є','и','і','ї','о','у','ю','я',
                'a','e','i','o','u','y'
            };

            Dictionary<char, int> counts = new Dictionary<char, int>();

            foreach (char v in vowels)
                counts[v] = 0;

            int total = 0;

            foreach (char c in text)
            {
                if (counts.ContainsKey(c))
                {
                    counts[c]++;
                    total++;
                }
            }

            string result = $"Всього голосних: {total}\n\n";

            foreach (var pair in counts)
            {
                if (pair.Value > 0)
                    result += $"{pair.Key} : {pair.Value}\n";
            }

            labelResult.Text = result;
        }

        private void textBoxInput_TextChanged(object sender, EventArgs e)
        {

        }
    }
}