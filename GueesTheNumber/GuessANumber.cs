using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GueesTheNumber
{
    public partial class GuessANumber : Form
    {
        static Random rnd = new Random();
        int rndNum = rnd.Next(0, 10);
        public GuessANumber()
        {
            InitializeComponent();
        }

        private void btnClick_Click(object sender, EventArgs e)
        {
            int guess = int.Parse(Text.Text);
            if (guess == rndNum)
            {
                MessageBox.Show("Correct");
            }
            else if (guess < rndNum)
            {
                MessageBox.Show("the number is higher");
            }
        }
    }
}
