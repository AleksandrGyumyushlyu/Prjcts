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

        public T Dequeue()
        {
            Node<T> tmp = this.firstItem;
            this.firstItem = this.firstItem.GetNext();
            tmp.SetNext(null);
            return tmp.GetValue();
        }

        public bool IsEmpty()
        {
            return this.firstItem == null;
        }
    }
}
