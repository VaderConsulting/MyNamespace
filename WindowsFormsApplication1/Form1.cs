using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MyNamespace.VB test = new MyNamespace.VB();
            string sUsername;
            sUsername = test.sUsername;

            string sComputername;
            sComputername = test.sComputername;
        }
    }
}
