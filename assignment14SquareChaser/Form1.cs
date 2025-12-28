using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

//Alex Spicer
//Square Chaser
//2025 - 12 -15

namespace assignment14SquareChaser
{
    public partial class Form1 : Form
    {
        //Global Variables

        //Objects Sizes
        Rectangle player1 = new Rectangle(10, 170, 20, 20);
        Rectangle player2 = new Rectangle(580, 170, 20, 20);
        Rectangle collectable = new Rectangle(295, 195, 10, 10);
        Rectangle boostCollectable = new Rectangle(330,220, 10, 10);

        //Scores
        int player1Score = 0;
        int player2Score = 0;

        //Player Speed
        //These need to be different because of the speed boosts
        int player1Speed = 3;
        int player2Speed = 3;

        //Booleans for pressing keys
        Boolean wDown = false;
        Boolean aDown = false;
        Boolean sDown = false;
        Boolean dDown = false;

        Boolean upArrowDown = false;
        Boolean downArrowDown = false;
        Boolean leftArrowDown = false;
        Boolean rightArrowDown = false;

        //Colors
        SolidBrush whiteBrush = new SolidBrush(Color.White);
        SolidBrush yellowBrush = new SolidBrush(Color.Yellow);
        SolidBrush greenBrush = new SolidBrush(Color.Green);
        SolidBrush pinkBrush = new SolidBrush(Color.Pink);

        bool player1BoostActive = false;
        bool player2BoostActive = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            //Creates the different objects around the screen
            g.FillRectangle(whiteBrush, collectable);
            g.FillEllipse(yellowBrush, boostCollectable);
            g.FillRectangle(greenBrush, player1);
            g.FillRectangle(pinkBrush, player2);


        }

        private Random randPosition = new Random();

        private void moveCollectible()
        {
            collectable.X = randPosition.Next(0, ClientSize.Width - collectable.Width); //Moves the collectible to a random spot on the x axis
            collectable.Y = randPosition.Next(0, ClientSize.Height - collectable.Height); //Moves the collectible to a random spot on the y axis
        }

        private void moveBoost()
        {
            //Selects a random place to move the boost to
            boostCollectable.X = randPosition.Next(0, ClientSize.Width - boostCollectable.Width);
            boostCollectable.Y = randPosition.Next(0, ClientSize.Height - boostCollectable.Height);
        }

        private void moveP1()
        {
            //Selects a random place to move player 1 to
            player1.X = randPosition.Next(0, ClientSize.Width -  player1.Width);
            player1.Y = randPosition.Next(0, ClientSize.Height - player1.Height);
        }

        private void moveP2()
        {
            //Selects a random place to move player 2 to
            player2.X = randPosition.Next(0,ClientSize.Width - player2.Width);
            player2.Y = randPosition.Next(0,ClientSize.Height - player2.Height);
        }

        private async void gameTimer_Tick(object sender, EventArgs e)
        {
            //move player 1
            //Move up
            if (wDown == true && player1.Y > 0)
            {
                player1.Y -= player1Speed;
            }
            //Move down
            if (sDown == true && player1.Y < this.Height - player1.Height)
            {
                player1.Y += player1Speed;
            }
            //Move right
            if (aDown == true && player1.X > 0)
            {
                player1.X -= player1Speed;
            }
            //Move left
            if (dDown == true && player1.X < this.Width - player1.Width)
            {
                player1.X += player1Speed;
            }

            //move player 2 
            if (upArrowDown == true && player2.Y > 0)
            {
                player2.Y -= player2Speed;
            }
            //Move down
            if (downArrowDown == true && player2.Y < this.Height - player2.Height)
            {
                player2.Y += player2Speed;
            }
            //Move right
            if (leftArrowDown == true && player2.X > 0)
            {
                player2.X -= player2Speed;
            }
            //Move left
            if (rightArrowDown == true && player2.X < this.Width - player2.Width)
            {
                player2.X += player2Speed;
            }

            
            //Collectable Stuff
            //Speed Boost
            if (player1.IntersectsWith(boostCollectable) && !player1BoostActive) //If the player interacts and boost is inactive
            {
                player1BoostActive = true; //Boost is true

                moveBoost();

                player1Speed = 5; //Makes the player faster
                await Task.Delay(1200); //Waits 1.2 seconds
                player1Speed = 3; //Returns the player to its default speed

                player1BoostActive = false; //Boost is false
                
            }
            else if (player2.IntersectsWith(boostCollectable) && !player2BoostActive)
            {
                player2BoostActive = true;

                moveBoost();

                player2Speed = 5;
                await Task.Delay(1200);
                player2Speed = 3;

                player2BoostActive= false;
            }

            //Square Collectable
            if (player1.IntersectsWith(collectable)) //If the player interacts with the square
            {
                moveCollectible();

                player1Score++; //Add one to the player's score
            }
            else if (player2.IntersectsWith(collectable))
            {
                moveCollectible();

                player2Score++;
            }

            //Updates the score labels to correctly update the score
            p1ScoreLabel.Text = "GREEN : " + player1Score;
            p2ScoreLabel.Text = "PINK : " + player2Score;

            //Ends game if the player gets 5 squares
            if (player1Score == 5)
            {
                winnerLabel.Text = "GREEN WINS";
                winnerLabel.Visible = true;
                
                gameTimer.Enabled = false;

                resetButton.Visible = true;
                exitButton.Visible = true;
                resetButton.Enabled = true;
                exitButton.Enabled = true;
            }
            else if (player2Score == 5)
            {
                winnerLabel.Text = "PINK WINS";
                winnerLabel.Visible= true;

                gameTimer.Enabled = false;
                
                resetButton.Visible= true;
                exitButton.Visible= true;
                resetButton.Enabled = true;
                exitButton.Enabled = true;
            }



                Invalidate();

        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            //Changes the booleans to be true if keys are pressed
            switch (e.KeyCode)
            {
                case Keys.W:
                    wDown = true;
                    break;
                case Keys.S:
                    sDown = true;
                    break;
                case Keys.A:
                    aDown = true;
                    break;
                case Keys.D: 
                    dDown = true; 
                    break;
                case Keys.Up:
                    upArrowDown = true;
                    break;
                case Keys.Down:
                    downArrowDown = true;
                    break;
                case Keys.Left:
                    leftArrowDown = true;
                    break;
                case Keys.Right:
                    rightArrowDown = true;
                    break;

            }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            //Changes the booleans to be false when the keys are released
            switch (e.KeyCode)
            {
                case Keys.W:
                    wDown = false;
                    break;
                case Keys.S:
                    sDown = false;
                    break;
                case Keys.A:
                    aDown = false;
                    break;
                case Keys.D:
                    dDown = false;
                    break;
                case Keys.Up:
                    upArrowDown = false;
                    break;
                case Keys.Down:
                    downArrowDown = false;
                    break;
                case Keys.Left:
                    leftArrowDown = false;
                    break;
                case Keys.Right:
                    rightArrowDown = false;
                    break;

            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            moveP1();
            moveP2();

            moveBoost();
            moveCollectible();
        }

        private void resetButton_Click(object sender, EventArgs e)
        {
            resetButton.Visible = false;
            exitButton.Visible = false;
            resetButton.Enabled = false;
            exitButton.Enabled = false;

            winnerLabel.Visible = false;

            gameTimer.Enabled = true;

            player1Score = 0;
            player2Score = 0;

            moveBoost();
            moveCollectible();

            moveP1();
            moveP2();
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
