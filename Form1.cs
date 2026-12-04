using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tic_Tac_Toe_Game.Properties;

namespace Tic_Tac_Toe_Game
{
    public partial class Form1 : Form
    {
        stGameStatus GameStatus;
        enPlayer PlayerTurn = enPlayer.Player1;

        enum enPlayer
        {
            Player1,Player2
        }

        enum enWinner
        {
         Player1, Player2,Draw,GameInProgress   
        }


        struct stGameStatus
        {
            public enWinner Winner;
            public bool GameOver;
            public short PlayCount;
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Color White = Color.FromArgb(255, 255, 255, 255);
            Pen Pen = new Pen(White);
            Pen.Width = 17;

            Pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            Pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            e.Graphics.DrawLine(Pen, 700, 112, 700, 430);
            e.Graphics.DrawLine(Pen, 590, 112, 590, 430);

            e.Graphics.DrawLine(Pen, 480, 212, 810, 212);
            e.Graphics.DrawLine(Pen, 480, 322, 810, 322);
        }

        public void ChangeImage(PictureBox P)
        {
            if (P.Tag.ToString() == "?")
            {
                switch(PlayerTurn)
                {
                    case enPlayer.Player1:
                        P.Image = Resources.X;
                        PlayerTurn = enPlayer.Player2;
                        lblTurn.Text = "Player 2";
                        GameStatus.PlayCount++;
                        P.Tag = "X";
                        CheckWinner();
                        break;
                    case enPlayer.Player2:
                        P.Image = Resources.O;
                        PlayerTurn = enPlayer.Player1;
                        lblTurn.Text = "Player 1";
                        GameStatus.PlayCount++;
                        P.Tag = "O";
                        CheckWinner();
                        break;
                }

            }
            else

            {
                MessageBox.Show("Wrong Choice", "Worng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (GameStatus.PlayCount == 9)
            {
                GameStatus.GameOver = true;
                GameStatus.Winner = enWinner.Draw;
                EndGame();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        public bool CheckValues(PictureBox P1, PictureBox P2,PictureBox P3)
        {
            if(P1.Tag.ToString() != "?"&&P1.Tag.ToString()==P2.Tag.ToString()&&P1.Tag.ToString()==P3.Tag.ToString())
            {
                P1.BackColor = Color.GreenYellow;
                P2.BackColor = Color.GreenYellow;
                P3.BackColor = Color.GreenYellow;

                if (P1.Tag.ToString() == "X")
                {
                    GameStatus.Winner = enWinner.Player1;
                    GameStatus.GameOver = true;
                    EndGame();
                    return true;
                }
                else
                {
                    GameStatus.Winner = enWinner.Player2;
                    GameStatus.GameOver = true;
                    EndGame();
                    return true;
                }
            }
            return false;
        }

        void EndGame()
        {

            lblTurn.Text = "Game Over";
            switch (GameStatus.Winner)
            {

                case enWinner.Player1:

                    lblWinner.Text = "Player1";
                    break;

                case enWinner.Player2:

                    lblWinner.Text = "Player2";
                    break;

                default:

                    lblWinner.Text = "Draw";
                    break;

            }

            MessageBox.Show("GameOver", "GameOver", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void CheckWinner()
        {


            if (CheckValues(pictureBox1, pictureBox2, pictureBox3))
                return;

            if (CheckValues(pictureBox4, pictureBox5, pictureBox6))
                return;

            if (CheckValues(pictureBox7, pictureBox8, pictureBox9))
                return;

            if (CheckValues(pictureBox1, pictureBox4, pictureBox7))
                return;

            if (CheckValues(pictureBox2, pictureBox5, pictureBox8))
                return;

            if (CheckValues(pictureBox3, pictureBox6, pictureBox9))
                return;

            if (CheckValues(pictureBox1, pictureBox5, pictureBox9))
                return;

            if (CheckValues(pictureBox3, pictureBox5, pictureBox7))
                return;


        }

        private void pictureBox_Click(object sender, EventArgs e)
        {
            ChangeImage((PictureBox) sender);
        } 


        private void Reset(PictureBox P)
        {
            P.Image = Resources.question_mark_96;
            P.Tag = "?";
            P.BackColor = Color.Transparent;

        }

        private void ResetGame()
        {
            Reset(pictureBox1);
            Reset(pictureBox2);
            Reset(pictureBox3);
            Reset(pictureBox4);
            Reset(pictureBox5);
            Reset(pictureBox6);
            Reset(pictureBox7);
            Reset(pictureBox8);
            Reset(pictureBox9);

            PlayerTurn = enPlayer.Player1;
            lblTurn.Text = "Player 1";
            GameStatus.PlayCount = 0;
            GameStatus.GameOver = false;
            GameStatus.Winner = enWinner.GameInProgress;
            lblWinner.Text = "In Progress";

        }
        private void btnRestart_Click(object sender, EventArgs e)
        {
            ResetGame();
        }

       
    }
}
