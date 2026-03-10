using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.IO; // Necessário para salvar e ler o arquivo

namespace SnakeGame
{
    public partial class Form1 : Form
    {
        private List<Rectangle> snake = new List<Rectangle>();
        private Rectangle food = new Rectangle();
        private string direction = "right";
        private int score = 0;
        private int highscore = 0;
        
        // Corrigindo a ambiguidade do Timer conforme solicitado
        private System.Windows.Forms.Timer gameTimer = new System.Windows.Forms.Timer();
        private Random rand = new Random();

        private int size = 20;
        private string filePath = "highscore.txt"; // Nome do arquivo de recorde

        public Form1()
        {
            this.Text = "Snake Game Classic";
            this.Width = 420;
            this.Height = 480;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.DoubleBuffered = true;

            gameTimer.Interval = 100;
            gameTimer.Tick += UpdateGame;
            
            this.KeyDown += ChangeDirection;
            this.Paint += GraphicsSettings;

            LoadHighScore(); // Carrega o recorde ao abrir o jogo
            StartGame();
        }

        private void LoadHighScore()
        {
            // Verifica se o arquivo existe, se sim, lê o valor
            if (File.Exists(filePath))
            {
                try
                {
                    string content = File.ReadAllText(filePath);
                    int.TryParse(content, out highscore);
                }
                catch { highscore = 0; }
            }
        }

        private void SaveHighScore()
        {
            // Grava o valor do recorde no arquivo de texto
            try
            {
                File.WriteAllText(filePath, highscore.ToString());
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao salvar recorde: " + ex.Message);
            }
        }

        private void StartGame()
        {
            gameTimer.Stop();
            direction = "right";
            score = 0;
            
            snake.Clear();
            snake.Add(new Rectangle(100, 100, size, size));
            snake.Add(new Rectangle(80, 100, size, size));
            snake.Add(new Rectangle(60, 100, size, size));

            GenerateFood();
            gameTimer.Start();
        }

        private void GenerateFood()
        {
            int posX = rand.Next(0, 20) * size;
            int posY = rand.Next(0, 20) * size;
            food = new Rectangle(posX, posY, size, size);
        }

        private void UpdateGame(object sender, EventArgs e)
        {
            for (int i = snake.Count - 1; i > 0; i--)
            {
                snake[i] = snake[i - 1];
            }

            var head = snake[0];
            if (direction == "left") head.X -= size;
            if (direction == "right") head.X += size;
            if (direction == "up") head.Y -= size;
            if (direction == "down") head.Y += size;
            snake[0] = head;

            if (head.X < 0 || head.Y < 0 || head.X >= 400 || head.Y >= 400)
                GameOver();

            for (int i = 1; i < snake.Count; i++)
            {
                if (head.IntersectsWith(snake[i]))
                    GameOver();
            }

            if (head.IntersectsWith(food))
            {
                score++;
                if (score > highscore)
                {
                    highscore = score;
                    SaveHighScore(); // Salva imediatamente ao bater o recorde
                }
                
                snake.Add(new Rectangle(snake.Last().X, snake.Last().Y, size, size));
                GenerateFood();
            }

            this.Invalidate();
        }

        private void ChangeDirection(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left && direction != "right") direction = "left";
            if (e.KeyCode == Keys.Right && direction != "left") direction = "right";
            if (e.KeyCode == Keys.Up && direction != "down") direction = "up";
            if (e.KeyCode == Keys.Down && direction != "up") direction = "down";
        }

        private void GraphicsSettings(object sender, PaintEventArgs e)
        {
            Graphics canvas = e.Graphics;
            canvas.FillEllipse(Brushes.Red, food);

            for (int i = 0; i < snake.Count; i++)
            {
                Brush snakeColor = (i == 0) ? Brushes.DarkGreen : Brushes.Green;
                canvas.FillRectangle(snakeColor, snake[i]);
                canvas.DrawRectangle(Pens.Black, snake[i]);
            }

            canvas.DrawString($"Score: {score}", new Font("Arial", 12, FontStyle.Bold), Brushes.Black, 10, 410);
            canvas.DrawString($"High Score: {highscore}", new Font("Arial", 12, FontStyle.Bold), Brushes.Blue, 250, 410);
        }

        private void GameOver()
        {
            gameTimer.Stop();
            MessageBox.Show($"Game Over! \nSua pontuação: {score}");
            StartGame();
        }
    }
}