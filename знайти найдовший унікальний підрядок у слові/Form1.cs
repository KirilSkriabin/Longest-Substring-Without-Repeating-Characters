using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace знайти_найдовший_унікальний_підрядок_у_слові
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string s = textBox1.Text;
            if (string.IsNullOrEmpty(s))
            {
                label1.Text = "Введіть слово";
                return;
            }

            string longestSubstring = "";
            string currentSubstring = "";

            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                int index = currentSubstring.IndexOf(c);

                if (index != -1)
                {
                    currentSubstring = currentSubstring.Substring(index + 1);
                }

                currentSubstring += c;

                if (currentSubstring.Length > longestSubstring.Length)
                {
                    longestSubstring = currentSubstring;
                }
            }

            label1.Text = "Підрядок: " + longestSubstring + " (Довжина: " + longestSubstring.Length + ")";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
