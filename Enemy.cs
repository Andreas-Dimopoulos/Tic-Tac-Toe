using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace tic_tac_toe
{
    internal class Enemy
    {
        //Int for the Dimensions
        int ar1;
        //Int for GameMode
        int ar2;
        //Int for the number of turns
        int turns;
        public Enemy() 
        {
            
        }

        //Second Constructor for managing necessary values from the form
        public Enemy(int num, int mode,int turn)
        {
            ar1 = num;
            ar2 = mode;
            turns = turn;
        }

        //Method for playing the enemy's turn
        public int MyTurn(List<int> buttonsToChoose, List<Button> buttonsToCheck)
        {
            if(buttonsToChoose.Count != 0)
            {
                Random random = new Random();
                int a = random.Next(buttonsToChoose.Count);
                if (ar2 == 1 && (turns + 1 < Math.Pow(ar1, 2)))
                {
                    buttonsToCheck[buttonsToChoose[a]].Text = "O";
                }
                else if (ar2 == 2)
                {
                    buttonsToCheck[buttonsToChoose[a]].Text = "O";
                }
                //Returning the chosen Button to update the list of available Buttons to play 
                return buttonsToChoose[a];
            }
            //Return value for exception handling
            return -1;
        }

        //Method for checking if Computer won 
        private void CheckForWin(List<Button> buttons, int ar1, int index)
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
                if (buttons[ar1 * (index / ar1) + i].Text == "O")
                {
                    sline++;
                }
                //Checking the column
                if (buttons[i * ar1 + (index % ar1)].Text == "O")
                {
                    scolumn++;
                }
                //Checking the diagonals
                if ((index == 0 || index % (ar1 + 1) == 0) && (buttons[i * (ar1 + 1)].Text == "O"))
                {
                    sdiag1++;
                }
                if ((buttons[(ar1 - 1) * (i + 1)].Text == "O"))
                {
                    sdiag2++;
                }
            }

            //Checking if there is a winner
            if (sline == ar1 || scolumn == ar1 || sdiag1 == ar1 || sdiag2 == ar1)
            {
                MessageBox.Show("Opponent WON!!!");
                Application.Exit();
            }
        }
    }
}
