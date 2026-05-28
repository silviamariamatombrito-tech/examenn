using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace examenn
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textusuario.Text == "brito" && textcontraseña.Text == "27"  )
			{
                this.Hide();
                Form2 app = new Form2();
                app.Show();
			}
            else
			{
                MessageBox.Show("datos incorrectos");
			}
}
	}
}

