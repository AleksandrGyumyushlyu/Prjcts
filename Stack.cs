using Prjcts;

namespace Prjcts
{
    public class Stack<T>
    {
        private Node<T> lastItem;

        public Stack()
        {
            this.lastItem = null;
        }

        public Stack(T value)
        {
            this.lastItem = new Node<T>(value);
        }

        public bool IsEmpty()
        {
            return this.lastItem == null;
        }

        public void Push(T value)
        {
            if (this.IsEmpty())
            {
                this.lastItem = new Node<T>(value);
            }
            else
            {
                this.lastItem = new Node<T>(value, this.lastItem);
            }
        }

        public T Pop()
        {
            Node<T> stash;

            stash = this.lastItem;
            this.lastItem = this.lastItem.GetNext();
            stash.SetNext(null);

            return stash.GetValue();
        }

        public T Top()
        {
            return this.lastItem.GetValue();
        }

        public override string ToString()
        {
            string allItems = "[";
            Node<T> curr = this.lastItem;

            if (!IsEmpty())
            {
                while (curr.GetNext() != null)
                {
                    allItems += curr.GetValue().ToString() + ", ";
                    curr = curr.GetNext();
                }
                allItems += curr.GetValue().ToString();
            }

            allItems += "]";
            return allItems;
        }
    }

    public class StackPractice
    {
        public static void Launcher()
        {
            StackPractice.UnitTest1();
        }

        public static Stack<T> BuildStack<T>(T[] arr)
        {
            Stack<T> s = new Stack<T>();
            for (int i = 0; i < arr.Length; i++)
            {
                s.Push(arr[i]);
            }

            return s;
        }

        public static Stack<T> BuildStackR<T>(T[] arr)
        {
            Stack<T> s = new Stack<T>();
            for (int i = arr.Length - 1; i >= 0; i++)
            {
                s.Push(arr[i]);
            }

            return s;
        }

        public static Stack<T> CopyStack<T>(Stack<T> s)
        {
            Stack<T> newStack = new Stack<T>();
            Stack<T> tempStack = new Stack<T>();

            while (!s.IsEmpty())
            {
                tempStack.Push(s.Pop());
            }

            while (!tempStack.IsEmpty())
            {
                newStack.Push(tempStack.Top());
                s.Push(tempStack.Pop());
            }

            return newStack;
        }

        public static bool AreEqual<T>(T val1, T val2)
        {
            return EqualityComparer<T>.Default.Equals(val1, val2);
        }

        public static bool SearchInt(Stack<int> s, int x)
        {
            Stack<int> stk = CopyStack(s);

            while(!stk.IsEmpty())
            {
                if (stk.Pop() == x)
                    return true;
            }
            return false;
        }

        public static bool IsSorted(Stack<int> s)
        {
            bool isSorted = true;
            Stack<int> tmp = new Stack<int>();
            int currNum = 0;
            int prevNum = 0;

            if (!s.IsEmpty())
            {
                prevNum = s.Pop();
                tmp.Push(prevNum);
            }

            while(!s.IsEmpty())
            {
                currNum = s.Pop();
                tmp.Push(currNum);
                if (currNum < prevNum)
                {
                    isSorted = false;
                }

                prevNum = currNum;
            }

            while(!tmp.IsEmpty())
            {
                currNum = tmp.Pop();
                s.Push(currNum);
            }

            return isSorted;
        }

        public static void RoundAbout<T>(Stack<T> s)
        {
            Stack<T> tmp = new Stack<T>();
            T firstItem;

            firstItem = s.Pop();

            while(!s.IsEmpty())
            {
                tmp.Push(s.Pop());
            }

            s.Push(firstItem);
            while(!tmp.IsEmpty())
            {
                s.Push(tmp.Pop());
            }
        }

        public static string BackX(Stack<string> addresses, string arg)
        {
            Stack<string> tmp = new Stack<string>();
            string seekedAddress;
            int xNum;
            char xIn;

            if (arg != "BackX" && arg != "Back")
            {
                Console.WriteLine($"option error: \"{arg}\" isn't an option");
                return "";
            }
            else if (arg == "BackX")
            {
                Console.Write("Enter number 2-9: ");
                xIn = Console.ReadKey().KeyChar;
                Console.WriteLine();
                if (xIn - '0' >= 2 && xIn - '0' <= 9)
                {
                    xNum = xIn - '0';
                }
                else
                {
                    Console.WriteLine($"number error: you can't get \"{xIn}\" addresses back");
                    return "";
                }

                for (int i = 0; i < xNum && !addresses.IsEmpty(); i++)
                {
                    tmp.Push(addresses.Pop());
                }

                if (!tmp.IsEmpty())
                {
                    seekedAddress = tmp.Top();
                }
                else
                {
                    Console.WriteLine("stack error: there is no address to return to");
                    seekedAddress = "";
                }

                return seekedAddress;
            }
            else
            {
                return addresses.Pop();
            }

        }

        public static bool AreSimilar(Stack<int> s1, Stack<int> s2)
        {
            Stack<int> c1 = CopyStack(s1);
 
            while (!c1.IsEmpty())
            {
                if (!SearchInt(s2, c1.Pop()))
                {
                    return false;
                }
            }

            return true;
        }

        public static bool IsIn<T>(Stack<T> s, T val)
        {
            Stack<T> tmp = new Stack<T>();

            while (!s.IsEmpty())
            {
                tmp.Push(s.Pop());
                if (AreEqual(tmp.Top(), val))
                {
                    return true;
                }
            }

            while (!tmp.IsEmpty())
            {
                s.Push(tmp.Pop());
            }

            return false;
        }

        public static bool IsInRecursive<T>(Stack<T> s, T val)
        {
            if (s.IsEmpty())
            {
                return false;
            }

            T x = s.Pop();
            bool isEqual = false;

            if (AreEqual(val, x))
            {
                isEqual = true;
            }
            else
            {
                isEqual = IsInRecursive(s, val);
            }

            s.Push(x);
            return isEqual;
        }

        public static bool AreSameRecursive<T>(Stack<T> s1, Stack<T> s2)
        {
            T x1, x2;
            bool areEqual = false;

            if (s1.IsEmpty() && s2.IsEmpty())
            {
                return true;
            }
            else if (s1.IsEmpty() || s2.IsEmpty())
            {
                return false;
            }

            x1 = s1.Pop();
            x2 = s2.Pop();

            if (AreEqual(x1, x2))
            {
                areEqual = AreSameRecursive(s1, s2);
            }

            s1.Push(x1);
            s2.Push(x2);

            return areEqual;
        }

        public static void RisesLowers(Stack<int> s)
        {
            Stack<int> tmp = new Stack<int>();
            bool firstIteration = true;
            bool foundBorder = false;
            int borderNum = 0;
            int lowerCount = 0;
            int risingCount = 0 ;

            while (!s.IsEmpty())
            {
                tmp.Push(s.Pop());

                if (firstIteration)
                {
                    firstIteration = false;
                    borderNum = tmp.Top();
                }
                else if (!foundBorder)
                {
                    if (tmp.Top() > borderNum)
                    {
                        borderNum = tmp.Top();
                        lowerCount++;
                    }
                    else if (tmp.Top() < borderNum)
                    {
                        foundBorder = true;
                        risingCount++;
                    }
                }
                else
                {
                    risingCount++;
                }
            }

            while (!tmp.IsEmpty())
            {
                s.Push(tmp.Pop());
            }

            Console.WriteLine(lowerCount > risingCount ? "Lowering sequence is longer" : "Rising sequence is longer");
        }

        public static int Sum(Stack<int> s)
        {
            if (s.IsEmpty())
            {
                return 0;
            }
            else
            {
                return s.Pop() + Sum(s);
            }
        }

        public static bool IsRisingOrLowering(Stack<int> s)
        {
            Stack<int> tmp = new Stack<int>();
            int temp = 0;

            bool risesLowers = false; // False - lowers, True - rises
            bool isInOrder = true;

            if (!s.IsEmpty())
            {
                temp = s.Pop();
                while (!s.IsEmpty())
                {
                    if (!risesLowers)
                    {
                        if (s.Top() > temp)
                        {
                            risesLowers = true;
                        }
                    }
                    else
                    {
                        if (s.Top() < temp)
                        {
                            isInOrder = false;
                        }
                    }

                    temp = s.Pop();
                }
            }

            while (!tmp.IsEmpty())
            {
                s.Push(tmp.Pop());
            }

            return isInOrder;
        }

        public static int TakeMin(Stack<int> s)
        {
            Stack<int> tmp = new Stack<int>();
            bool firstItr = true;
            int minValue = 0;

            while (!s.IsEmpty())
            {
                if (firstItr)
                {
                    firstItr = false;
                    minValue = s.Top();
                }
                else if (minValue > s.Top())
                {
                    minValue = s.Top();
                }
                tmp.Push(s.Pop());
            }


            while (!tmp.IsEmpty())
            {
                if (tmp.Top() == minValue)
                {
                    tmp.Pop();
                }
                else
                {
                    s.Push(tmp.Pop());
                }
            }

            return minValue;
        }

        public static int TakeMinRecursive(Stack<int> s, int minValue = int.MaxValue) // Googled that
        {
            if (s.IsEmpty())
            {
                return minValue;
            }

            int x = s.Pop();
            int rt;

            if (x < minValue)
            {
                rt = TakeMinRecursive(s, x);
            }
            else
            {
                rt = TakeMinRecursive(s, minValue);
            }

            if (rt != x)
            {
                s.Push(x);
            }

            return rt;
        }

        public static void SortStack(Stack<int> s)
        {
            Stack<int> tmp = new Stack<int>();
            int minVal;

            while (!s.IsEmpty())
            {
                minVal = TakeMinRecursive(s);
                tmp.Push(minVal);
            }

            while (!tmp.IsEmpty())
            {
                s.Push(tmp.Pop());
            }
        }

        public static void Decrypt(string str)
        {
            Stack<char> strS = new Stack<char>();
            string newStr = "";
            int i = 0;
            while (i < str.Length)
            {
                for (int j = 0; j < 5 && i < str.Length; j++, i++)
                {
                    strS.Push(str[i]);
                }

                while(!strS.IsEmpty())
                {
                    newStr += strS.Pop();
                }
            }

            Console.WriteLine(newStr);
        }

        public static int MaxSequenceLength(Stack<int> s)
        {
            Stack<int> tmpS = new Stack<int>();
            int length = 1;
            int maxLength = 0;
            int tmp = 0;

            if (!s.IsEmpty())
            {
                tmp = s.Pop();
            }

            while (!s.IsEmpty())
            {
                if (tmp + 1 == s.Top())
                {
                    length++;
                    if (length > maxLength)
                    {
                        maxLength = length;
                    }
                }
                else
                {
                    length = 1;
                }

                tmp = s.Top();

                tmpS.Push(s.Pop());
            }


            while (!tmpS.IsEmpty())
            {
                s.Push(tmpS.Pop());
            }

            return maxLength;
        }

        public static void UnitTest1()
        {
            // Stack<int> stack1 = BuildStack(Funcs.GenArr(17, 0, 100));
            // Console.WriteLine(stack1);

            Stack<string> stack2 = BuildStack(["Cooking", "GitHub", "Stationery", "SomeBullshit"]);
            Stack<int> stack3 = BuildStack([2, 3, 5, 6]);
            Stack<int> stack4 = BuildStack([3, 2, 6, 5]);
            Stack<int> stack5 = BuildStack([2, 3, 4, 5, 8, 5, 4, 3, 2, 1]);
            Stack<int> stack6 = BuildStack([7, 6, 5, 4, 3]);
            Stack<int> tmpStack;
            // Console.WriteLine(stack2);
            //
            // Console.WriteLine($"Task5: {IsSorted(stack1)}");
            // RoundAbout(stack1);
            // Console.WriteLine($"Task6: {stack1}\n");

            // Console.WriteLine(BackX(stack2, "Back"));
            // Console.WriteLine(stack2);
            // Console.WriteLine(BackX(stack2, "BackX"));
            // Console.WriteLine(stack2);

            // Console.WriteLine(stack3);
            // Console.WriteLine(stack4);
            // Console.WriteLine(AreSimilar(stack3, stack4));
            //
            // Console.WriteLine(IsIn(stack2, "Cooking"));
            // Console.WriteLine(IsIn(stack2, "Aboba"));

            // Console.WriteLine(IsIn(stack3, 3));
            // Console.WriteLine("Second");
            // Console.WriteLine(IsIn(stack3, 7));

            // Console.WriteLine("IsInRTrue");
            // Console.WriteLine(IsInRecursive(stack3, 3));
            // Console.WriteLine("IsInRFalse");
            // Console.WriteLine(IsInRecursive(stack3, 7));

            // Console.WriteLine(AreSameRecursive(stack3, CopyStack(stack3)));
            // Console.WriteLine(stack3);
            // Console.WriteLine(stack3);
            // Console.WriteLine(AreSameRecursive(stack3, stack4));
            // Console.WriteLine(stack3);
            // Console.WriteLine(stack4);

            // RisesLowers(stack5);

            // 13b: The function purpose is to copy the stack

            // 15b: To reverse the stack
            // 15c: O(n) because going the length n 3 times, and O(3n) = O(n) and cuz there aren't nested loops

            // Console.WriteLine(IsRisingOrLowering(stack3));
            // Console.WriteLine(IsRisingOrLowering(stack6));
            // Console.WriteLine(IsRisingOrLowering(stack4));

            // tmpStack = CopyStack(stack5);
            // Console.WriteLine(TakeMin(tmpStack));
            //
            // tmpStack = CopyStack(stack5);
            // Console.WriteLine(TakeMinRecursive(tmpStack));

            // tmpStack = BuildStack([4, 7, 5, 8, 3, 9, 2, 6, 1]);
            // SortStack(tmpStack); // Time complexity is O(n²) (Cool symbols :D ¹²³‰↑↓∞←→—–≠±) because it's going over the same stack
            // Console.WriteLine(tmpStack); // over the cycles, so it's nested loops and it's O(n²)

            // Decrypt("Test1Test2Test3s p a");
            // Console.WriteLine(MaxSequenceLength(stack5));
        }
    }
}
