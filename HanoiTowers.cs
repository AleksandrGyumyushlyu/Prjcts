namespace Prjcts
{
    public class HanoiTowers
    {
        Stack<int>[] towers = new Stack<int>[3];
        int numOfDiscs;

        public HanoiTowers(int numOfDiscs = 3)
        {
            if (numOfDiscs > 10 || numOfDiscs < 3)
            {
                numOfDiscs = 3;
            }

            this.towers[0] = new Stack<int>();
            this.towers[1] = new Stack<int>();
            this.towers[2] = new Stack<int>();

            for (int i = numOfDiscs; i > 0; i--)
            {
                this.towers[0].Push(i);
            }

            this.numOfDiscs = numOfDiscs;
        }

        public bool MoveDisc(int fromPoleNum, int toPoleNum)
        {
            if (fromPoleNum > 3 || fromPoleNum < 0 || toPoleNum > 3 || toPoleNum < 0 || fromPoleNum == toPoleNum)
            {
                return false;
            }

            if (towers[fromPoleNum].IsEmpty())
            {
                return false;
            }

            if (IsEmpty(toPoleNum) || towers[toPoleNum].Top() > towers[fromPoleNum].Top())
            {
                towers[toPoleNum].Push(towers[fromPoleNum].Pop());
                return true;
            }
            else
            {
                return false;
            }
        }

        public int GetNumOfDiscs()
        {
            return this.numOfDiscs;
        }

        public int GetNumOfDiscs(int poleNum)
        {
            if (poleNum > 3 || poleNum < 0)
            {
                return 0;
            }

            Stack<int> tmp = new Stack<int>();
            int numOfDiscs = 0;

            while (!this.towers[poleNum].IsEmpty())
            {
                tmp.Push(this.towers[poleNum].Pop());
                numOfDiscs++;
            }

            while (!tmp.IsEmpty())
            {
                this.towers[poleNum].Push(tmp.Pop());
            }

            return numOfDiscs;
        }

        public bool IsEmpty(int poleNum)
        {
            if (poleNum > 3 || poleNum < 0)
            {
                return true;
            }

            return this.towers[poleNum].IsEmpty();
        }

        public int GetSizeTopDisc(int poleNum)
        {
            if (poleNum > 3 || poleNum < 0)
            {
                return 0;
            }
            
            if (!this.IsEmpty(poleNum))
            {
                return this.towers[poleNum].Top();
            }
            else
            {
                return 0;
            }
        }

        public override string ToString()
        {
            return $"Tower1: {this.towers[0]}\nTower2: {this.towers[1]}\nTower3: {this.towers[2]}";
        }
    }

    public class PlayingTowers
    {
        public static void UnitTest()
        {
            HanoiTowers t = new HanoiTowers(5);

            Console.WriteLine(t);

            Console.WriteLine(t.MoveDisc(0, 1));
            Console.WriteLine(t);

            Console.WriteLine(t.GetNumOfDiscs());
            Console.WriteLine(t.GetNumOfDiscs(0));
            Console.WriteLine(t.GetNumOfDiscs(1));
            Console.WriteLine(t.GetSizeTopDisc(1));

            Console.WriteLine(t.MoveDisc(1, 0));
            Console.WriteLine(t);
            Console.WriteLine(t.IsEmpty(1));
            Console.WriteLine(t.IsEmpty(2));
        }
    }
}
