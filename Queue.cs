using Prjcts;

namespace Prjcts
{
    public class Queue<T>
    {
        private Node<T> lastItem;
        private Node<T> firstItem;

        public Queue()
        {
            this.lastItem = null;
            this.firstItem = null;
        }

        public Queue(T value)
        {
            this.lastItem = new Node<T>(value);
            this.firstItem = new Node<T>(value);
        }

        public void Insert(T value)
        {
            if (this.firstItem == null)
            {
                this.firstItem = new Node<T>(value);
                this.lastItem = this.firstItem;
            }
            else
            {
                this.lastItem.SetNext(new Node<T>(value));
                this.lastItem = this.lastItem.GetNext();
            }
        }

        public T Head()
        {
            return this.firstItem.GetValue();
        }

        public T Remove()
        {
            Node<T> tmp = this.firstItem;
            this.firstItem = this.firstItem.GetNext();
            tmp.SetNext(null);

            if (this.firstItem == null)
            {
                this.lastItem = null;
            }

            return tmp.GetValue();
        }

        public bool IsEmpty()
        {
            return this.firstItem == null;
        }

        public override string ToString()
        {
            Node<T> curr = this.firstItem;
            string rt = "";

            rt += "[";
            while (curr != null)
            {
                rt += $"{curr.GetValue()}";
                if (curr.GetNext() != null)
                {
                    rt += ", ";
                }
                curr = curr.GetNext();
            }
            rt += "]";

            return rt;
        }
    }

    public class QueuePractice
    {
        public static void Launcher()
        {
            QueuePractice.UnitTest();
        }

        public static Queue<T> BuildQueue<T>(T[] arr)
        {
            Queue<T> s = new Queue<T>();
            for (int i = 0; i < arr.Length; i++)
            {
                s.Insert(arr[i]);
            }

            return s;
        }

        public static void MakeUnique(Queue<int> q)
        {
            Queue<int> newQ = new Queue<int>();
            bool firstItr = true;
            int was = 0;;

            while (!q.IsEmpty())
            {
                if (firstItr)
                {
                    newQ.Insert(q.Remove());
                    was = q.Head();
                    firstItr = false;
                }
                else if (was != q.Head())
                {
                    was = q.Head();
                    newQ.Insert(q.Remove());
                }
                else
                {
                    q.Remove();
                }
            }

            while (!newQ.IsEmpty())
            {
                q.Insert(newQ.Remove());
            }
        }

        public static bool Gamble(Queue<string> q, int num)
        {
            int i = 0;
            for (; i <= num && q.Head() != "Gold"; i++)
            {
                q.Insert(q.Remove());
            }

            return num == i;
        }

        public static void UnitTest()
        {
            Queue<int> q1 = BuildQueue([2, 2, 2, 4, 4, 4, 5, 5, 6, 6, 6, 6, 6, 7]);
            Queue<string> q2 = BuildQueue(["Red", "Green", "Yellow", "Blue", "Gold", "Purple", "Magenta", "Orange"]);
            Console.WriteLine(q1);

            MakeUnique(q1);
            Console.WriteLine(q1);

            Console.WriteLine(q2);
            Console.WriteLine(Gamble(q2, 4));
            Console.WriteLine(Gamble(q2, 7));
        }
    }
}
