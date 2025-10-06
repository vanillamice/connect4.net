using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

namespace ConnectFour
{
    public partial class Form1 : Form
    {
        private GameBoard gameBoard;
        private AIPlayer aiPlayer;
        private ScoreManager scoreManager;
        private Button[,] buttons;
        private Label statusLabel;
        private Label scoreLabel;
        private Button resetButton;
        private int currentPlayer = GameConstants.PLAYER;
        private bool isGameOver = false;

        public Form1()
        {
            InitializeComponent();
            InitializeGame();
        }

        private void InitializeGame()
        {
            this.Text = "Connect 4 - Player vs AI";
            this.Size = new Size(GameConstants.COLS * GameConstants.CELL_SIZE + 40, 
                                 GameConstants.ROWS * GameConstants.CELL_SIZE + 180);
            this.BackColor = Color.FromArgb(30, 30, 50);

            gameBoard = new GameBoard();
            aiPlayer = new AIPlayer(gameBoard);
            scoreManager = new ScoreManager();
            buttons = new Button[GameConstants.ROWS, GameConstants.COLS];

            gameBoard.MoveMade += OnMoveMade;
            gameBoard.GameOver += OnGameOver;
            aiPlayer.AIMoveMade += OnAIMoveMade;
            scoreManager.ScoreChanged += OnScoreChanged;

            CreateUI();
            UpdateStatus("Your turn! (Red Circle)", Color.White);
        }

        private void CreateUI()
        {
            statusLabel = new Label
            {
                Font = new Font("Arial", 14, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(GameConstants.COLS * GameConstants.CELL_SIZE, 30),
                Location = new Point(10, 10),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(statusLabel);

            scoreLabel = new Label
            {
                Text = "Player: 0 | AI: 0 | Draws: 0",
                Font = new Font("Arial", 12),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(GameConstants.COLS * GameConstants.CELL_SIZE, 25),
                Location = new Point(10, 45),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(scoreLabel);

            resetButton = new Button
            {
                Text = "New Game",
                Font = new Font("Arial", 12, FontStyle.Bold),
                Size = new Size(150, 40),
                Location = new Point((GameConstants.COLS * GameConstants.CELL_SIZE - 150) / 2 + 10, 
                                    GameConstants.ROWS * GameConstants.CELL_SIZE + 90),
                BackColor = Color.FromArgb(60, 60, 100),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            resetButton.Click += (s, e) => ResetGame();
            this.Controls.Add(resetButton);

            for (int row = 0; row < GameConstants.ROWS; row++)
            {
                for (int col = 0; col < GameConstants.COLS; col++)
                {
                    Button btn = new Button
                    {
                        Size = new Size(GameConstants.CELL_SIZE - 10, GameConstants.CELL_SIZE - 10),
                        Location = new Point(col * GameConstants.CELL_SIZE + 15, 
                                            row * GameConstants.CELL_SIZE + 85),
                        BackColor = Color.FromArgb(50, 50, 80),
                        FlatStyle = FlatStyle.Flat,
                        Tag = col
                    };
                    btn.Click += OnColumnClick;
                    btn.Paint += OnButtonPaint;
                    buttons[row, col] = btn;
                    this.Controls.Add(btn);
                }
            }
        }

        private void OnColumnClick(object sender, EventArgs e)
        {
            if (isGameOver || currentPlayer == GameConstants.AI) return;

            Button btn = (Button)sender;
            int col = (int)btn.Tag;

            if (gameBoard.MakeMove(col, GameConstants.PLAYER))
            {
                if (!isGameOver)
                {
                    currentPlayer = GameConstants.AI;
                    UpdateStatus("AI is thinking...", Color.Yellow);
                    System.Windows.Forms.Timer aiTimer = new System.Windows.Forms.Timer { Interval = 500 };
                    aiTimer.Tick += (s, args) =>
                    {
                        aiTimer.Stop();
                        aiPlayer.MakeMove();
                    };
                    aiTimer.Start();
                }
            }
        }

        private void OnMoveMade(object sender, GameEventArgs e)
        {
            buttons[e.Row, e.Col].Invalidate();
        }

        private void OnAIMoveMade(object sender, GameEventArgs e)
        {
            if (!isGameOver)
            {
                currentPlayer = GameConstants.PLAYER;
                UpdateStatus("Your turn! (Red Circle)", Color.White);
            }
        }

        private void OnGameOver(object sender, GameOverEventArgs e)
        {
            isGameOver = true;
            
            if (e.IsDraw)
            {
                scoreManager.AddDraw();
                UpdateStatus("It's a Draw!", Color.Orange);
            }
            else if (e.Winner == GameConstants.PLAYER)
            {
                scoreManager.AddWin(GameConstants.PLAYER);
                UpdateStatus("🎉 You Win! 🎉", Color.Lime);
            }
            else
            {
                scoreManager.AddWin(GameConstants.AI);
                UpdateStatus("AI Wins!", Color.Red);
            }
        }

        private void OnScoreChanged(object sender, ScoreChangedEventArgs e)
        {
            scoreLabel.Text = $"Player: {e.PlayerScore} | AI: {e.AIScore} | Draws: {e.Draws}";
        }

        private void OnButtonPaint(object sender, PaintEventArgs e)
        {
            Button btn = (Button)sender;
            int col = (int)btn.Tag;
            int row = Array.IndexOf(buttons.Cast<Button>().ToArray(), btn) / GameConstants.COLS;

            int cellValue = gameBoard.GetCell(row, col);
            if (cellValue == GameConstants.EMPTY) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            int padding = 15;
            int size = btn.Width - padding * 2;

            if (cellValue == GameConstants.PLAYER)
            {
                Brush brush = new SolidBrush(Color.FromArgb(220, 50, 50));
                g.FillEllipse(brush, padding, padding, size, size);
                brush.Dispose();
            }
            else
            {
                Pen pen = new Pen(Color.FromArgb(50, 150, 220), 8);
                pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                g.DrawLine(pen, padding, padding, btn.Width - padding, btn.Height - padding);
                g.DrawLine(pen, btn.Width - padding, padding, padding, btn.Height - padding);
                pen.Dispose();
            }
        }

        private void UpdateStatus(string text, Color color)
        {
            statusLabel.Text = text;
            statusLabel.ForeColor = color;
        }

        private void ResetGame()
        {
            gameBoard.Reset();
            isGameOver = false;
            currentPlayer = GameConstants.PLAYER;
            UpdateStatus("Your turn! (Red Circle)", Color.White);
            
            foreach (Button btn in buttons)
                btn.Invalidate();
        }
    }
}
