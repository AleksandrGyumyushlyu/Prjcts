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

            for (int i = 1; i <= numOfDiscs; i++)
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

            if (towers[toPoleNum].Top() > towers[fromPoleNum].Top())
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

            }
        }
    }
}
