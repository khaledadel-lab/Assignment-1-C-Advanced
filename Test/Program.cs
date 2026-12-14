namespace Test
{
    internal class Program
    {

        #region Question2
        class Container<T>
        {

            private List<T> items = new List<T>();
            public void Add(T item)
            {
                items.Add(item);
            }

            public T Get(int index)
            {
                return items[index];
            }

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
