using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TetrisGame
{
    public class BlockQueue /*quản lý việc sinh ra các khối Tetris một cách ngẫu nhiên,
                             * đồng thời đảm bảo trò chơi không lặp lại cùng một khối liên tiếp.*/
    {
        private readonly Block[] blocks = new Block[]
        {
            new IBlock(),
            new JBlock(),
            new LBlock(),
            new OBlock(),
            new SBlock(),
            new TBlock(),
            new ZBlock()
        };

        private readonly Random random = new Random(); //Sinh khối mới một cách ngẫu nhiên

        public Block NextBlock { get; private set; } /*Đại diện cho khối sẽ xuất hiện tiếp theo

        Thường được dùng để hiển thị trước cho người chơi*/

        public BlockQueue() //Khối tiếp theo được RandomBlock
        {
            NextBlock = RandomBlock();
        }

        private Block RandomBlock() //Hàm chọn ngẫu nhiên một khối từ mảng blocks
        {
            return blocks[random.Next(blocks.Length)];
        }

        public Block GetAndUpdate() /*Trả về khối hiện tại (NextBlock) cho trò chơi
                                    Sau đó tạo ra khối mới và gán lại cho NextBlock*/
        {
            Block block = NextBlock;
            do
            {
                NextBlock = RandomBlock();
            }while(block.Id == NextBlock.Id);

            return block;
        }
    }
}
