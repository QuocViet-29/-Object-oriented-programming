using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
namespace TetrisGame;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private MediaPlayer musicPlayer = new MediaPlayer();  // dùng để phát nhạc
    private bool isGameOverMusicPlayed = false;           // tránh lặp lại nhạc Game Over
    private readonly ImageSource[] tileImages = new ImageSource[] //	Mảng ảnh để hiển thị lưới Tetris
    {
        new BitmapImage(new Uri("TetrisAssets/TileEmpty.png", UriKind.Relative)),
        new BitmapImage(new Uri("TetrisAssets/TileCyan.png", UriKind.Relative)),
        new BitmapImage(new Uri("TetrisAssets/TileBlue.png", UriKind.Relative)),
        new BitmapImage(new Uri("TetrisAssets/TileOrange.png", UriKind.Relative)),
        new BitmapImage(new Uri("TetrisAssets/TileYellow.png", UriKind.Relative)),
        new BitmapImage(new Uri("TetrisAssets/TileGreen.png", UriKind.Relative)),
        new BitmapImage(new Uri("TetrisAssets/TilePurple.png", UriKind.Relative)),
        new BitmapImage(new Uri("TetrisAssets/TileRed.png", UriKind.Relative))
    };

    private readonly ImageSource[] blockImages = new ImageSource[] //Các khối
    {
        new BitmapImage(new Uri("TetrisAssets/Block-Empty.png", UriKind.Relative)),
        new BitmapImage(new Uri("TetrisAssets/Block-I.png", UriKind.Relative)),
        new BitmapImage(new Uri("TetrisAssets/Block-J.png", UriKind.Relative)),
        new BitmapImage(new Uri("TetrisAssets/Block-L.png", UriKind.Relative)),
        new BitmapImage(new Uri("TetrisAssets/Block-O.png", UriKind.Relative)),
        new BitmapImage(new Uri("TetrisAssets/Block-S.png", UriKind.Relative)),
        new BitmapImage(new Uri("TetrisAssets/Block-T.png", UriKind.Relative)),
        new BitmapImage(new Uri("TetrisAssets/Block-Z.png", UriKind.Relative))
    };

    private readonly Image[,] imageControls;
    private readonly int maxDelay = 1000;
    private readonly int minDelay = 75;
    private readonly int delayDecrease = 25;
    private GameState gameState = new GameState();

    public MainWindow()
    {
        InitializeComponent();
        imageControls = SetupGameCanvas(gameState.GameGrid);
        // Phát nhạc nền
        musicPlayer.Open(new Uri("TetrisAssets/tetris music.mp3", UriKind.Relative));
        musicPlayer.Volume = 0.5;  // âm lượng từ 0.0 -> 1.0
        musicPlayer.MediaEnded += (s, e) =>
        {
            musicPlayer.Position = TimeSpan.Zero;
            musicPlayer.Play();  // lặp lại nhạc khi kết thúc
        };
        musicPlayer.Play();
    }

    private Image[,] SetupGameCanvas(GameGrid grid)
    {
        Image[,] imageControls = new Image[grid.Rows, grid.Columns];
        int cellSize = 25;

        for (int row = 0; row < grid.Rows; row++)
        {
            for (int column = 0; column < grid.Columns; column++)
            {
                Image imageControl = new Image
                {
                    Width = cellSize,
                    Height = cellSize,
                };
                Canvas.SetLeft(imageControl, column * cellSize);
                Canvas.SetTop(imageControl, (row - 2) * cellSize);
                GameCanvas.Children.Add(imageControl);
                imageControls[row, column] = imageControl;
            }
        }
        return imageControls;
    }

    private void DrawGrid(GameGrid gameGrid)
    {
        for (int r = 0; r < gameGrid.Rows; r++)
        {
            for (int c = 0; c < gameGrid.Columns; c++)
            {
                int id = gameGrid[r, c];
                imageControls[r, c].Opacity = 1;
                imageControls[r, c].Source = tileImages[id];
            }
        }
    }
    
    private void DrawBlock(Block block)
    {
        foreach (Position p in block.TilePositions())
        {
            imageControls[p.Row, p.Column].Source = tileImages[block.Id];
        }
    }

    private void DrawNextBlock(BlockQueue blockQueue)
    {
        Block next = blockQueue.NextBlock;
        NextImage.Source = blockImages[next.Id];
    }
    private void DrawHeldBlock(Block heldBlock)
    {
        if (heldBlock == null)
        {
            HoldImage.Source = blockImages[0];
            return;
        }
        else
            HoldImage.Source = blockImages[heldBlock.Id];
    }

    private void DrawGhostBlock(Block block)
    {
        int dropDistance = gameState.BlockDropDistance();
        foreach (Position p in block.TilePositions())
        {
            imageControls[p.Row + dropDistance, p.Column].Opacity = 0.25;
            imageControls[p.Row + dropDistance, p.Column].Source = tileImages[block.Id];
        }
       
    }
    private void DrawGameState(GameState gameState)
    {
        DrawGrid(gameState.GameGrid);
        DrawGhostBlock(gameState.CurrentBlock);
        DrawBlock(gameState.CurrentBlock);
        DrawNextBlock(gameState.BlockQueue);
        DrawHeldBlock(gameState.HeldBlock);
        ScoreText.Text = $"Score: {gameState.Score}";
    }

    private async Task GameLoop()
    {
        DrawGameState(gameState);
        while (!gameState.GameOver)
        {
            int delay = Math.Max(minDelay, maxDelay - (gameState.Score * delayDecrease));
            await Task.Delay(delay);
            gameState.MoveBlockDown();
            DrawGameState(gameState);
        }
        GameOverMenu.Visibility = Visibility.Visible;
        finalScoreText.Text = $"Score: {gameState.Score}";
        // Chuyển sang nhạc Game Over
        if (!isGameOverMusicPlayed)
        {
            musicPlayer.Stop();  // Dừng nhạc cũ
            musicPlayer.Open(new Uri("TetrisAssets/gameover.mp3", UriKind.Relative));
            musicPlayer.Play();
            isGameOverMusicPlayed = true;
        }
    }

    private void Window_KeyDown(object sender, KeyEventArgs e) // phím người chơi bấm
    {
        if (gameState.GameOver)
        {
            return;
        }

        switch (e.Key)
        {
            case Key.Space:
                gameState.DropBlock(); //Rơi xuống ngay lập tức
                break;
            case Key.Left:
                gameState.MoveBlockLeft();  // Di chuyển sang trái
                break;
            case Key.Right:
                gameState.MoveBlockRight(); // Di chuyển sang phải
                break;
            case Key.Down:
                gameState.MoveBlockDown(); // Di chuyển xuống dưới
                break;
            case Key.Up:
                gameState.RotateBlockCW(); //Xoay theo chiều kim đồng hồ
                break;
            case Key.Z:
                gameState.RotateBlockCCW(); // Xoay ngược chiều kim đồng hồ
                break;
            case Key.C:
                gameState.HoldBlock(); //Giữ
                break;
            
            default:
                return;
        }
        DrawGameState(gameState);
    }
    private async void GameCanvas_Loaded(object sender, RoutedEventArgs e) //	Vòng lặp game: tự động rơi khối
    {
        await GameLoop();
    }
    private async void PlayAgain_Click(object sender, RoutedEventArgs e) //	Xử lý khi bấm “Chơi lại”
    {
       gameState = new GameState();
        // Add logic to reset the game and start again
        GameOverMenu.Visibility = Visibility.Hidden;
        // Reset nhạc nền khi chơi lại
        musicPlayer.Stop();
        musicPlayer.Open(new Uri("TetrisAssets/tetris music.mp3", UriKind.Relative));
        musicPlayer.Play();
        isGameOverMusicPlayed = false;
        // Reset other game elements as needed
        await GameLoop();
    }
}