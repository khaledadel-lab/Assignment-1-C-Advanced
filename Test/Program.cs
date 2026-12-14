using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Test
{
    internal class Program
    {

        #region Question2
        //class Container<T>
        //{

        //    private List<T> items = new List<T>();
        //    public void Add(T item)
        //    {
        //        items.Add(item);
        //    }

        //    public T Get(int index)
        //    {
        //        return items[index];
        //    }

        //} 
        #endregion

        #region Question3
        //public class Pair<TKey, TValue>
        //{

        //    public TKey Key { get; set; }
        //    public TValue Value { get; set; }

        //    public Pair(TKey key, TValue value)
        //    {
        //        Key = key;
        //        Value = value;
        //    }

        //} 
        #endregion

        #region Question4
        ////Q4: What is a generic method? Write Swap < T > method.
        ////A method declared with its own type parameter (< T >) so it can operate on different data types.

        //public static void Swap<T>(ref T a, ref T b)
        //{
        //    T temp = a;
        //    a = b;
        //    b = temp;
        //}

        #endregion

        #region Question5
        public static T FindMax<T>(T a, T b) where T : IComparable
        {
            return a.CompareTo(b) > 0 ? a : b;
        } 
        #endregion
        static void Main(string[] args)
        {
            #region َQuestion1
            //Q1: What is a generic class? Why use generics? 
            //A class defined with type parameters (<T>) that works with any data type.
            //Used for type safety, performance (no boxing/unboxing) and code reusability. 
            #endregion

            

        }
    }
}
