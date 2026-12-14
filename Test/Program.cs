using System.Data;
using System.Reflection.Metadata;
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
        //public static T FindMax<T>(T a, T b) where T : IComparable
        //{
        //    return a.CompareTo(b) > 0 ? a : b;
        //} 
        #endregion

        #region Question6
        //Q6: What is a generic interface? Write IRepository<T>.
        //An interface defined with type parameters(<T>) so implementing classes specify the exact entity type they handle.

        interface IRepository<T>
        {
            void Add(T item);
            void Delete(T item);
            T GetById(int id);
        }
        #endregion

        #region Question7
        ////Q7: What is the 'struct' constraint? Write an example.
        ////Restricts T to non-nullable value types( int, double, struct).

        //class Container<T> where T : struct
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

        #region Question8
        //// Q8: What is the 'class' constraint? Write an example.
        ////Restricts T to reference types (classes, interfaces, arrays).

        //class Container<T> where T : class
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

        #region Question9
        ////Q9: What is the 'new()' constraint? Write an example.
        ////Requires T to have a public parameterless constructor so instances can be created using new T().

        //public class Factory<T> where T : new()
        //{
        //    public T CreateInstance()
        //    {
        //        return new T();
        //    }
        //} 
        #endregion

        #region Question10
        ////Q10: What is the interface constraint? Write an example.
        ////Requires T to implement a specific interface.

        //public class Sorter<T> where T : IComparable<T>
        //{
        //    public int Compare(T x, T y)
        //    {
        //        return x.CompareTo(y);
        //    }
        //} 
        #endregion

        #region Question11
        ////Q11: What is the base class constraint? Write an example.
        ////Requires T to be or inherit from a specific base class.

        //public class Entity
        //{
        //    public int Id { get; set; }
        //}

        //public class EntityService<T> where T : Entity
        //{
        //    public void PrintId(T item)
        //    {
        //        Console.WriteLine(item.Id);
        //    }
        //} 
        #endregion

        #region Question12
        ////Q12: How do you apply multiple constraints? Write an example.
        ////Combine constraints with commas after where T : (primary constraint first, interfaces next, and new () last).

        //public class Manager<T> where T : Entity, IComparable<T>, new()
        //{
        //    public T CreateDefault()
        //    {
        //        return new T();
        //    }
        //} 
        #endregion

        #region Question13
        //Q13: What does the 'default' keyword do in generics?
        //Returns null for reference types and zero false for value types when the exact type of T is unknown. 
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
