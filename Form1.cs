using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab11
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }
        private void btnProcess_Click(object sender, EventArgs e)
        {
            lstLog.Items.Clear();

            if (string.IsNullOrWhiteSpace(txtDocument.Text))
            {
                MessageBox.Show("Введіть назву документа!");
                return;
            }

            Document doc = new Document(txtDocument.Text);

            Handler manager = new Manager();
            Handler accountant = new Accountant();
            Handler director = new Director();

            manager.SetNext(accountant);
            accountant.SetNext(director);

            manager.Handle(doc, lstLog);
        }
    }
}
    