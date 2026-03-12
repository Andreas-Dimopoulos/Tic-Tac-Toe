using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace tic_tac_toe
{
    public partial class Form2 : Form
    {
        Pen p;
        Graphics g;
        //ar1 refers to the dimensions
        int ar1;
        //ar2 refers to whether steals are allowed or not
        int ar2;
        //ar3 refers to whether there are two players or you play against the computer
        bool ar3;
        //Getting the dimensions of the screen to create the buttons 
        int x = Screen.PrimaryScreen.Bounds.Width;
        int y = Screen.PrimaryScreen.Bounds.Height;
        //Variables to store the starting coordinates of the new buttons
        int btnsx, btnsy;
        //Counter of the turns that have been played(for performance reasons)
        int turns;
        //List to keep record of all the buttons
        List<Button> buttons = new List<Button>();
        //List to keep record of what buttons are available for the opponent to play
        List<int> avBtns = new List<int>();
        //Boolean to determine whose turn it is to play 
        bool turn;
        public Form2()
        {
            InitializeComponent();
        }

        //Second Constructor for getting the dimensions from Form1
        public Form2(int dimensions, int choice, bool opp)
        {
            InitializeComponent();
            ar1 = dimensions;
            ar2 = choice;
            ar3 = opp;
            turn = true;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            p = new Pen(Color.Black, 3);
            g = this.CreateGraphics();
            for(int i = 0; i < ar1; i++)
            {
                for(int j = 0; j < ar1; j++)
                {
                    //Calculating the dimensions of the Buttons
                    int sz = (int)((y - 300 - 10 * (ar1 - 1)) / ar1);
                    //Calculating the coordinates of the Buttons
                    btnsx = (x - y + 300) / 2 + (sz + 10)*j;
                    btnsy = 150 + (sz + 10)*i;
                    //Generating the Buttons
                    Button btn = new Button();
                    btn.Name = (i*ar1 + j).ToString();
                    btn.Text = null;
                    btn.Location = new Point(btnsx, btnsy);
                    btn.Size = new Size(sz, sz);
                    //c is for the Font size
                    float c = 200 / ar1;
                    btn.Font = new Font("Sans Serif", c);
                    if (ar3)
                    {
                        btn.Click += new System.EventHandler(button_Clk2);
                    }
                    else
                    {
                        btn.Click += new System.EventHandler(button_Clk1);
                    }                
                    btn.TextChanged += new System.EventHandler(button_txtChanged);
                    Controls.Add(btn);
                    //Adding the made Button to the list of existing Buttons
                    buttons.Add(btn);
                    avBtns.Add(i * ar1 + j);
                }
            }
        }

        //Method for dispaying the X or O if playing singleplayer with a friend 
        private void button_Clk1(object b,  EventArgs e)
        {
            //Casting the sender object to Button to be able to read and modify its properties
            Button button = (Button)b;
            if(ar2 == 1)
            {
                if (button.Text == "")
                {
                    if (turn)
                    {
                        button.Text = "X";
                    }
                    else
                    {
                        button.Text = "O";
                    }
                    turn = !turn;
                }
                else
                {
                    MessageBox.Show("Not available place!!");
                }
            }
            else if(ar2 == 2)
            {
                if (turn)
                {
                    button.Text = "X";
                }
                else
                {
                    button.Text = "O";
                }
                turn = !turn;
            }
            if (turns >= ar1 * 2 - 1)
            {
                CheckForWin(int.Parse(button.Name), button.Text);
            }
        }

        //Method for displaying the X or O if there is an opponent
        private void button_Clk2(object o, EventArgs e)
        {
            //Casting Sender Object to type Button 
            Button b = (Button)o;
            //Creating an instance of class Enemy
            Enemy opp = new Enemy(ar1, ar2, turns);
            if(ar2 == 1)
            {
                if (b.Text == "")
                {
                    b.Text = "X";
                    avBtns.Remove(int.Parse(b.Name));
                }
                else
                {
                    MessageBox.Show("Not available place!!");
                }
                CheckForWin(int.Parse(b.Name), "X");
                int j = opp.MyTurn(avBtns, buttons);
                updateList(avBtns);
                if(j != -1)
                {
                    CheckForWin(j, "O");
                }
            }
            else if (ar2 == 2)
            {
                b.Text = "X";
                CheckForWin(int.Parse(b.Name), "X");
                int j = opp.MyTurn(avBtns, buttons);
                updateList(avBtns);
                if (j != -1)
                {
                    CheckForWin(j, "O");
                }
            }
        }

        private void button_txtChanged (object o, EventArgs e)
        {
            Button b = (Button)o;
            if(b.Text == "X" || b.Text == "O")
            {
                turns++;
            }
        }

        //Method for Checking if someone won
        private void CheckForWin(int index, string txt)
        {
            //Variable for the lines
            int sline = 0;
            //Variable for the columns
            int scolumn = 0;
            //Variable for the diagonal
            int sdiag1 = 0;
            //Variable for the other diagonal
            int sdiag2 = 0;
            for (int i = 0; i < ar1; i++)
            {
                //Checking the line
                if (buttons[ar1 * (index / ar1) + i].Text == txt)
                {
                    sline++;
                }
                //Checking the column
                if (buttons[i * ar1 + (index % ar1)].Text == txt)
                {
                    scolumn++;
                }
                //Checking the diagonals
                if((index == 0 || index % (ar1 + 1) == 0) && (buttons[i * (ar1 + 1)].Text == txt))
                {
                    sdiag1++;
                }
                if ((buttons[(ar1 - 1) * (i + 1)].Text == txt))
                {
                    sdiag2++;
                }
            }

            //Checking if there is a winner
            if (sline == ar1 || scolumn == ar1 || sdiag1 == ar1 || sdiag2 == ar1)
            {
                if(txt == "X")
                {
                    MessageBox.Show("Congrats player 1 you are the winner");
                }
                else
                {
                    MessageBox.Show("Congrats player 2 you are the winner");
                }
                Application.Exit();
            }

            //Checking if there is a draw
            if (turns == Math.Pow(ar1, 2) && ar2 == 1)
            {
                MessageBox.Show("Draw");
                Application.Exit();
            }
        }
        
        //Method for updating the list of available Buttons for opponent to choose
        private void updateList (List<int> lst)
        {
            if(ar2 == 1)
            {
                for (int i = 0; i < buttons.Count; i++)
                {
                    if (buttons[i].Text != "")
                    {
                        avBtns.Remove(int.Parse(buttons[i].Name));
                    }
                }
            }
            else if(ar2 == 2)
            {
                for(int i = 0; i < buttons.Count; i++)
                {
                    if(buttons[i].Text == "O")
                    {
                        avBtns.Remove(int.Parse(buttons[i].Name));
                    }
                }
            }
                
        }
    }
}
