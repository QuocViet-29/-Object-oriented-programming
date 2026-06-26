using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TetrisGame
{
    public class GameState
    {
        private Block currentBlock;
        public Block CurrentBlock //Khối người chơi đang điều khiển
        {
            get => currentBlock;
            private set
            {
                currentBlock = value;
                currentBlock.Reset();
                for (int i = 0; i < 2; i++)
                {
                    currentBlock.Move(1, 0);
                    if (!BlockFits())
                    {
                        currentBlock.Move(-1, 0);
                    }
                }
            }
        }

        public GameGrid GameGrid { get; } //Lưới chính để chứa các khối đã rơi
        public BlockQueue BlockQueue { get; } //Quản lý khối tiếp theo
        public bool GameOver { get; private set; } 

        public int Score { get; private set; }
        public Block HeldBlock { get; private set; } = null!;
        public bool CanHold { get; private set; }
        public GameState()
        {
            GameGrid = new GameGrid(22,10); //Khởi tạo lưới 22 dòng x 10 cột
            BlockQueue = new BlockQueue(); //Lấy khối đầu tiên để chơi
            CurrentBlock = BlockQueue.GetAndUpdate();
            currentBlock = CurrentBlock;
            CanHold = true; //Cho phép “hold” khối
        }

        private bool BlockFits() //Kiểm tra khối hiện tại có nằm hợp lệ trong lưới không
        {
            foreach (Position p in CurrentBlock.TilePositions())
            {
                if (!GameGrid.IsEmpty(p.Row, p.Column))
                {
                    return false;
                }
            }
            return true;
        }
        public void HoldBlock()
        {
            if (!CanHold)
            {
                return;
            }
            if (HeldBlock == null)
            {
                HeldBlock = CurrentBlock;
                CurrentBlock = BlockQueue.GetAndUpdate();
            }
            else
            {
                Block temp = CurrentBlock;
                CurrentBlock = HeldBlock;
                HeldBlock = temp;
            }
            CanHold = false;
        }

        public void RotateBlockCW() //Xoay theo chiều kim đồng hồ
        {
            CurrentBlock.RotateCW();
            if (!BlockFits())
            {
                CurrentBlock.RotateCCW();
            }
        }
        public void RotateBlockCCW() //Xoay ngược chiều kim đồng hồ
        {
            CurrentBlock.RotateCCW();
            if (!BlockFits())
            {
                CurrentBlock.RotateCW();
            }
        }

        public void MoveBlockLeft() //Di chuyển sang trái
        {
            CurrentBlock.Move(0, -1);
            if (!BlockFits())
            {
                CurrentBlock.Move(0, 1);
            }
        }
        public void MoveBlockRight() //Di chuyển sang phải
        {
            CurrentBlock.Move(0, 1);
            if (!BlockFits())
            {
                CurrentBlock.Move(0, -1);
            }
        }

       

        public void PlaceBlock() //Khi khối không thể rơi nữa ->dán nó vào lưới
        {
            foreach (Position p in CurrentBlock.TilePositions())
            {
                GameGrid[p.Row, p.Column] = CurrentBlock.Id;
            }
            Score += GameGrid.ClearFullRows();
            if (IsGameOver())
            {
                GameOver = true;
            }
            else
            {
                CurrentBlock = BlockQueue.GetAndUpdate();
                CanHold = true;
            }
        }

        public void MoveBlockDown()
        {
            CurrentBlock.Move(1, 0);
            if (!BlockFits())
            {
                CurrentBlock.Move(-1, 0);
                PlaceBlock();
            }
        }

        public bool IsGameOver() //khi game kết thúc
        {
            return !(GameGrid.IsRowEmpty(0) && GameGrid.IsRowEmpty(1));
        }

        private int TileDropDistance(Position p) //Tính số hàng một điểm của khối có thể rơi
        {
            int drop = 0;
            while (GameGrid.IsEmpty(p.Row + drop + 1, p.Column))
            {
                drop++;
            }
            return drop;
        }
        public int BlockDropDistance() //Tính số hàng một điểm của khối có thể rơi
        {
            int drop = GameGrid.Rows;
            foreach (Position p in CurrentBlock.TilePositions())
            {
                drop = System.Math.Min(drop, TileDropDistance(p));
            }
            return drop;
        }

        public void DropBlock() //Làm khối rơi ngay lập tức 
        {
            CurrentBlock.Move(BlockDropDistance(), 0);
            PlaceBlock();
        }
    }
}
