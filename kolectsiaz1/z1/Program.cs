using System;
using System.Collections;
using System.Collections.Generic;

namespace Lab
{
    public class SmartStack<T> : IEnumerable<T>
    {
        private T[] mas;
        private int count;

        public SmartStack()
        {
            mas = new T[4];
            count = 0;
        }

        public SmartStack(int capacity)
        {
            mas = new T[capacity];
            count = 0;
        }

        public SmartStack(IEnumerable<T> collection)
        {
            if (collection == null)
                throw new ArgumentNullException("collection");

            int n = 0;
            foreach (T x in collection)
                n++;
            mas = new T[n];
            count = n;
            int i = n - 1;
            foreach (T x in collection)
                mas[i--] = x;
        }

        public int Count { get { return count; } }

        public int Capacity { get { return mas.Length; } }

        public void Push(T item)
        {
            if (count == mas.Length)
            {
                T[] newMas = new T[mas.Length * 2];
                for (int i = 0; i < count; i++)
                    newMas[i] = mas[i];
                mas = newMas;
            }
            mas[count++] = item;
        }

        public void PushRange(IEnumerable<T> collection)
        {
            if (collection == null)
                throw new ArgumentNullException("collection");

            int n = 0;
            foreach (T x in collection)
                n++;
            T[] temp = new T[n];
            int k = 0;
            foreach (T x in collection)
                temp[k++] = x;
            for (int i = n - 1; i >= 0; i--)
                Push(temp[i]);
        }

        public T Pop()
        {
            if (count == 0)
                throw new InvalidOperationException("Стек пуст");
            return mas[--count];
        }

        public T Peek()
        {
            if (count == 0)
                throw new InvalidOperationException("Стек пуст");
            return mas[count - 1];
        }

        public bool Contains(T item)
        {
            for (int i = 0; i < count; i++)
                if (mas[i].Equals(item))
                    return true;
            return false;
        }

        public IEnumerator<T> GetEnumerator()
        {
            for (int i = count - 1; i >= 0; i--)
                yield return mas[i];
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public T this[int depth]
        {
            get
            {
                if (depth < 0 || depth >= count)
                    throw new ArgumentOutOfRangeException("depth");
                return mas[count - 1 - depth];
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            SmartStack<int> st = new SmartStack<int>(new int[] { 1, 2, 3 });
            Console.WriteLine("Count = " + st.Count + ", Capacity = " + st.Capacity);

            st.Push(4);
            st.Push(5);
            Console.WriteLine("после Push: Count = " + st.Count + ", Capacity = " + st.Capacity);

            st.PushRange(new int[] { 10, 20 });
            Console.Write("стек сверху вниз: ");
            foreach (int x in st)
                Console.Write(x + " ");
            Console.WriteLine();

            Console.WriteLine("Peek = " + st.Peek() + ", Pop = " + st.Pop());
            Console.WriteLine("Contains 3: " + st.Contains(3) + ", st[0] = " + st[0]);

            try { int x = st[100]; }
            catch (ArgumentOutOfRangeException) { Console.WriteLine("индексатор за границей - ок"); }

            try { new SmartStack<int>().Pop(); }
            catch (InvalidOperationException) { Console.WriteLine("Pop из пустого стека - ок"); }

            Console.ReadKey();
        }
    }
}