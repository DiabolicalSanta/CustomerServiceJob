using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Json;

namespace CustomerServiceJob
{
    public partial class Form1 : Form
    {
        Random random = new Random();
        Player player;
        double total;
        public Form1()
        {
            InitializeComponent();
        }

        public void generateItems1(PictureBox pb)
        {
            //random.Next(0, 5);
            switch (random.Next(0, 5))
            {
                case 0:
                    pb.Image = Properties.Resources.Apple;
                    total += 1.50;
                    break;

                case 1:
                    pb.Image = Properties.Resources.Beans;
                    total += 3.50;
                    break;

                case 2:
                    pb.Image = Properties.Resources.Celery;
                    total += 2.99;
                    break;

                case 3:
                    pb.Image = Properties.Resources.Pasta;
                    total += 5.99;
                    break;

                default:
                    pb.Image = null;
                    break;
            }
        }

        private void startBtn_Click(object sender, EventArgs e)
        {
            total = 0;
            customerPbx.Image = Properties.Resources.Customer;
            generateItems1(item1Pbx);
            generateItems1(item2Pbx);
            generateItems1(item3Pbx);
            generateItems1(item4Pbx);
            totalLbl.Text = "Total: " + total;

            //startBtn.Hide();
            loadDataBtn.Hide();
        }

        private void saveProgressBtn_Click(object sender, EventArgs e)
        {
           

            MessageBox.Show("Saved successfully!");
        }

        private void loadDataBtn_Click(object sender, EventArgs e)
        {
           // player = new Player();

            MessageBox.Show("Loaded Progress");
        }
    }
}
