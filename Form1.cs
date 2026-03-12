using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace tic_tac_toe
{
    public partial class Form1 : Form
    {
        int x = Screen.PrimaryScreen.Bounds.Width;
        int y = Screen.PrimaryScreen.Bounds.Height;
        int call;
        //is used to determine if the opponent is the computer
        bool opp;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("First you need to select the rules!");
            button1.Hide();
            button2.Hide();
            call = 1;
            timer1.Enabled = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            //Setting the locations to be out of the border of the screen to make the sliding effect
            button1.Location = new Point(x / 2 - 50, y + 100);
            button2.Location = new Point(x/2 - 40, y + 180);
            label1.Location = new Point(x + 100, y / 2 - 20);
            textBox1.Location = new Point(x + 185, y / 2 + 10);
            radioButton1.Location = new Point(x + 110, y / 2 + 40);
            radioButton2.Location = new Point(x + 210, y / 2 + 40);
            checkBox1.Location = new Point(x + 170, y / 2 + 70);
            button3.Location = new Point(x + 170, y / 2 + 100);
            call = 0;
            timer1.Enabled = true;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //call = 0 refers to deployment of Button1, Button2
            if (call == 0)
            {
                int tempy1 = button1.Location.Y;
                int tempy2 = button2.Location.Y;
                button1.Location = new Point(button1.Location.X, tempy1 - (y / 100));
                button2.Location = new Point(button2.Location.X, tempy2 - (y / 100));
                if (button1.Location.Y < y / 2 - 25)
                {
                    timer1.Enabled = false;
                }
            }
            //call = 1 refers to deployment of Button3, Label1, TextBox1, Radio
            else if (call == 1)
            {
                //changing the X for label1
                int tempx1 = label1.Location.X;
                //changing the X for textBox1
                int tempx2 = textBox1.Location.X;
                //changing the X for radioButton1
                int tempx3 = radioButton1.Location.X;
                //changing the X for radioButton2
                int tempx4 = radioButton2.Location.X;
                //changing the X for button3
                int tempx5 = button3.Location.X;
                label1.Location = new Point(tempx1 - (x / 200), label1.Location.Y);
                textBox1.Location = new Point(tempx2 -  (x / 200), textBox1.Location.Y);
                radioButton1.Location = new Point(tempx3 - (x / 200), radioButton1.Location.Y);
                radioButton2.Location = new Point(tempx4 - (x / 200), radioButton2.Location.Y);
                checkBox1.Location = new Point(tempx5 - (x / 200), checkBox1.Location.Y);
                button3.Location = new Point(tempx5 - (x / 200), button3.Location.Y);
                if(label1.Location.X < x / 2 - 90)
                {
                    timer1.Enabled = false;
                }
            }
            else if (call == 10000)
            {
                timer1.Enabled = false;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //Checking all the invalid senarios
            if (textBox1.Text.Length == 0)
            {
                MessageBox.Show("Please fill the text box with an odd number");
                textBox1.Clear();
            }
            else if (!int.TryParse(textBox1.Text, out int result))
            {
                MessageBox.Show("Only numeric values are allowed");
                textBox1.Clear();
            }
            else if (int.TryParse(textBox1.Text, out int dimensions) && dimensions % 2 == 0)
            {
                MessageBox.Show("Only odd numbers are valid as dimensions");
                textBox1.Clear();
            }
            else if (radioButton1.Checked == false && radioButton2.Checked == false)
            {
                MessageBox.Show("You need to select one of the two options");
            }
            else 
            {
                MessageBox.Show("Let's play!\nGood luck!!!");
                if(checkBox1.Checked)
                {
                    opp = false;
                }
                else
                {
                    opp = true;
                }
                if(radioButton1.Checked) 
                {
                    this.Hide();
                    Form2 myForm = new Form2(int.Parse(textBox1.Text), 2, opp);
                    myForm.Show();
                }
                else if(radioButton2.Checked)
                {
                    this.Hide();
                    Form2 myForm = new Form2(int.Parse(textBox1.Text), 1, opp);
                    myForm.Show();
                }
            }
        }
    }
}
