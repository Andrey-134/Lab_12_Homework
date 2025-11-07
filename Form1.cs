using System;
using System.Windows.Forms;

namespace Lab_12_Homework
{
    public partial class Form1 : Form
    {
        private int clicks = 0;
        private int timeLeft = 10;
        private Timer gameTimer;

        public Form1()
        {
            InitializeComponent();
            InitializeTimer();
            UpdateUI();
        }

        private void InitializeTimer()
        {
            gameTimer = new Timer();
            gameTimer.Interval = 1000;
            gameTimer.Tick += GameTimer_Tick;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!gameTimer.Enabled)
            {
                gameTimer.Start();
            }

            clicks++;
            UpdateUI();
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            timeLeft--;

            if (timeLeft <= 0)
            {
                gameTimer.Stop();
                button1.Enabled = false;
            }

            UpdateUI();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ResetGame();
        }

        private void ResetGame()
        {
            gameTimer.Stop();
            clicks = 0;
            timeLeft = 10;
            button1.Enabled = true;
            UpdateUI();
        }

        private void UpdateUI()
        {
            label1.Text = $"Время: {timeLeft}";
            label2.Text = $"Нажатий: {clicks}";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
