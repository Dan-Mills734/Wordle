using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace Wordle
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //Global variables
        List<TextBox> TxtLetters = new List<TextBox>();
        int Guesses = 0;
        string StrPath = Application.StartupPath + "\\Words.txt";
        string TargetWord = "";

        private void Form1_Load(object sender, EventArgs e)
        {
            //Local variables
            int xPos = 0;
            int yPos = 0;

            for (int i = 0; i < 30; i++)    //Creating the textboxes
            {
                TxtLetters.Add(new TextBox());
                TxtLetters[i].Width = 50;
                TxtLetters[i].Height = 50;
                TxtLetters[i].Left = 460 + xPos;
                TxtLetters[i].Top = 115 + yPos;
                TxtLetters[i].BackColor = Color.White;
                TxtLetters[i].Font = new Font("Franklin Gothic", 28);
                TxtLetters[i].TextAlign = HorizontalAlignment.Center;
                TxtLetters[i].TextChanged += new EventHandler(TextChanged);
                TxtLetters[i].KeyPress += new KeyPressEventHandler(KeyPressed);
                Controls.Add(TxtLetters[i]);

                if ((i + 1) % 5 == 0)
                {
                    xPos = 0;
                    yPos += 75;
                }
                else
                    xPos += 75;

                if (i > 4)
                    TxtLetters[i].Enabled = false;
            }

            TargetWord = GenerateWord();
            TxtLetters[0].Focus();
        }

        private void BtnGuess_Click(object sender, EventArgs e)
        {
            string UserGuess = "";

            for (int i = 0; i < 5; i++)     //Puts all the letters into one word
                UserGuess += TxtLetters[i + Guesses * 5].Text;

            if (LengthCheck(UserGuess, 5) == false) //Checks that the user has entered a 5 letter word
                return;

            if (IsValidWord(UserGuess) == false)
            {
                MessageBox.Show("Not in word list", "Input error");
                for (int i = 0; i < 5; i++)
                    TxtLetters[i + Guesses * 5].Clear();
                TxtLetters[Guesses * 5].Focus();
                return;
            }

            for (int i = 0; i < 5; i++) //Checking for green and yellow letters
            {
                if (IsGreen(UserGuess[i], TargetWord[i]))
                    TxtLetters[i + Guesses * 5].BackColor = Color.Green;
                else if (IsYellow(TargetWord[i], UserGuess))
                {
                    for (int j = 0; j < UserGuess.Length; j++)
                    {
                        if (UserGuess[j] == TargetWord[i])
                        {
                            TxtLetters[j + Guesses * 5].BackColor = Color.Yellow;
                            break;
                        }    
                    }
                }
            }

            for (int i = 0; i < 5; i++)
            {
                if (TxtLetters[i + Guesses * 5].BackColor != Color.Yellow && TxtLetters[i + Guesses * 5].BackColor != Color.Green)
                    TxtLetters[i + Guesses * 5].BackColor = Color.Gray;
            }

            for (int i = 0; i < 5; i++)     //Enabling and disabling the correct textboxes
            {
                TxtLetters[i + Guesses * 5].Enabled = false;
                if (Guesses < 5)
                    TxtLetters[i + (Guesses + 1) * 5].Enabled = true;
            }

            Guesses++;
            if (Guesses < 6)
                TxtLetters[Guesses * 5].Focus();

            if (UserGuess == TargetWord)
            {
                MessageBox.Show("Well done! You got it in " + Guesses.ToString(), "GG");
                Restart();
            }
            else if (Guesses > 5)
            {
                MessageBox.Show("You couldn't guess " + TargetWord, "Loser");
                Restart();
            }
        }

        private bool IsValidWord(string Word)
        {
            //Local variables
            int Lines = CountLines();
            StreamReader TextReader = new StreamReader(StrPath);  //Opens the file for reading

            for (int i = 0; i < Lines; i++)
                if (TextReader.ReadLine().ToUpper() == Word.ToUpper())
                {
                    TextReader.Close();
                    return true;
                }    
            TextReader.Close();
            return false;
        }
        
        private new void TextChanged(object sender, EventArgs e)
        {
            //Local variables
            TextBox TextBoxChanged = (TextBox)sender;   //Finding which textbox was changed
            int Number = 0;

            for (int i = 0; i < 5; i++) //Finds the correct textbox from the list
            {
                if (TextBoxChanged == TxtLetters[i + Guesses * 5])
                    Number = i + Guesses * 5;
            }

            if (TypeCheck(TxtLetters[Number].Text) == false)    //Prevents the user from typing anything other than a letter
            {
                TxtLetters[Number].Clear();
                return;
            }

            if (TxtLetters[Number].Text.Length > 1)     //Prevents the user entering more than 1 letter in each box
                TxtLetters[Number].Text = TxtLetters[Number].Text.Remove(TxtLetters[Number].Text.Length - 1);

            TxtLetters[Number].Text = TxtLetters[Number].Text.ToUpper();    //Changes the letter to uppercase

            if (Number % 5 == 4)
                BtnGuess.Focus();
            else
                TxtLetters[Number + 1].Focus();
        }

        private void KeyPressed(object sender, KeyPressEventArgs e)
        {
            TextBox TextBoxChanged = (TextBox)sender;   //Finding which textbox was changed
            int Number = 0;

            for (int i = 0; i < 5; i++) //Finds the correct textbox from the list
            {
                if (TextBoxChanged == TxtLetters[i + Guesses * 5])
                    Number = i + Guesses * 5;
            }

            if (e.KeyChar == (char)Keys.Back)
            {
                Number -= 1;
                TxtLetters[Number].Clear();
                TxtLetters[Number].Focus();
            }
        }

        private bool LengthCheck(string String, int Length)
        {
            if (String.Length != Length)
                return false;
            else
                return true;
        }

        private bool TypeCheck(string String)
        {
            if (String.All(char.IsLetter) == true)
                return true;
            else
                return false;
        }

        private int CountLines()
        {
            //Local variables
            int Lines = 0;
            StreamReader TextReader = new StreamReader(StrPath);  //Opens the file for reading

            while (TextReader.ReadLine() != null)   //Counts amount of lines
                Lines++;

            TextReader.Close();
            return Lines;
        }

        private string GenerateWord()
        {
            //Local variables
            Random rng = new Random();
            int Number;
            string Word = "";
            StreamReader TextReader = new StreamReader(StrPath);  //Opens the file for reading

            Number = rng.Next(0, CountLines());
            for (int i = 0; i < Number; i++)
                Word = TextReader.ReadLine();
            return Word.ToUpper();
        }

        private bool IsGreen(char UserChar, char TargetChar)
        {
            if (UserChar == TargetChar)
                return true;
            else
                return false;
        }

        private bool IsYellow(char TargetChar, string Word)
        {
            for (int i = 0; i < Word.Length; i++)
            {
                if (TargetChar == Word[i])
                    return true;
            }
            return false;
        }

        private void Restart()
        {
            TargetWord = GenerateWord();
            Guesses = 0;

            for (int i = 0; i < 30; i++)
            {
                TxtLetters[i].Clear();
                TxtLetters[i].BackColor = Color.White;
                if (i > 4)
                    TxtLetters[i].Enabled = false;
                else
                    TxtLetters[i].Enabled = true;
            }
            TxtLetters[0].Focus();
        }
    }
}
