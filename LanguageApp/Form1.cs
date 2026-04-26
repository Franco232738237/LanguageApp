using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LanguageApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string language = txtLanguage.Text.Trim();

        
            if (string.IsNullOrEmpty(language))
            {
                MessageBox.Show("Please enter a programming language.", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (lstLanguages.Items.Contains(language))
            {
                MessageBox.Show("This language already exists in the list.", "Duplicate Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

         
            lstLanguages.Items.Add(language);

           
            txtLanguage.Clear();

            
           
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {

            if (lstLanguages.SelectedItem == null)
            {
                MessageBox.Show("Please select a language to remove.", "Selection Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string removedLanguage = lstLanguages.SelectedItem.ToString();

           
            lstLanguages.Items.Remove(removedLanguage);
        }

        private void txtLanguage_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
