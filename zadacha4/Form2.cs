using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace zadacha4
{
    public partial class Form2 : Form
    {
        Visitor visitor1 = new Visitor("Анна");
        Visitor visitor2 = new Visitor("Борис");
        Visitor visitor3 = new Visitor("Виктор");
        
        public Form2()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
           listBox1.Items.Add( visitor1.PrintInfo());
            listBox1.Items.Add(visitor2.PrintInfo());
            listBox1.Items.Add(visitor3.PrintInfo());
            listBox1.Items.Add(Visitor.ShowTotalVisitors());
        }
    }
}
