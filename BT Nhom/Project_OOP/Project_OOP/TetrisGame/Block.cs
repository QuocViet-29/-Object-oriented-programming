using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TetrisGame
{
    public abstract class Block
    {
        protected abstract Position[][] Tiles { get; } //Mỗi khối có nhiều hình dạng ứng với các trạng thái xoay (rotation).
        protected abstract Position StartOffset { get; } //Vị trí khởi tạo của khối trên lưới (hàng và cột bắt đầu).

        public abstract int Id { get; } //Mỗi loại khối sẽ có ID riêng

        private int rotationState;
        private Position offset;

        public Block()
        {
            //Khi khởi tạo block, gán tọa độ hiện tại = vị trí bắt đầu
            offset = new Position(StartOffset.Row, StartOffset.Column); 
        }

        public IEnumerable<Position> TilePositions()
        {
            foreach (Position p in Tiles[rotationState])
            {
                yield return new Position(p.Row + offset.Row, p.Column + offset.Column);
            }
        }

        public void RotateCW() //Xoay theo chiều kim đồng hồ.
        {
            rotationState = (rotationState + 1) % Tiles.Length;
        }

        public void RotateCCW() //Xoay ngược chiều kim đồng hồ.
        {
            if (rotationState == 0)
            {
                rotationState = Tiles.Length - 1;
            }
            else
            {
                rotationState--;
            }
        }   

        public void Move(int rows, int columns) //Di chuyển khối theo số hàng và cột được chỉ định (rơi xuống, trái/ phải)
        {
            offset.Row += rows;
            offset.Column += columns;
        }

        public void Reset() //Đặt lại khối về trạng thái ban đầu
        {
            rotationState = 0;
            offset.Row = StartOffset.Row;
            offset.Column = StartOffset.Column;
        }
    }
}
