namespace Generics__Operator_overloading
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Implicit, Explicit
            //Book book1 = new()
            //{
            //    Id = 1342211,
            //    Name = "Denizle Sohbet"
            //};
            //Book book2 = new()
            //{
            //    Id = 2345543,
            //    Name = "Qardas Payi"
            //};
            //Book book3 = new()
            //{
            //    Id = 3666435,
            //    Name = "Veten Hesreti"
            //};
            //BookList bookList = new();
            //bookList.Add(book1);
            //bookList.Add(book2);
            //bookList.Add(book3);
            //bookList.GetAll();

            //Book FindItem = bookList.GetById(1342211);
            //Console.WriteLine(FindItem.Name);
            #endregion

            #region Generic
            //DataList<Book> bookList = new();
            //bookList.Add(new Book { Name = "Nurcahan ve Gulbadam", Id = 6676});
            //bookList.Add(new Book { Name = "Eyyubun Nagillari", Id = 6677 });

            //bookList.GetAll();
            #endregion

            #region Operator Overloading
            Employee employee = new(7);
            Student student = new(19);

            if (employee > student)
            {
                Console.WriteLine(true);
            }
            #endregion


        }
    }

    #region Implicit, Explicit
    public class Book
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class  BookList
    {
        private Book[] arr;
        public BookList()
        {
            arr = [];
        }
        public void Add(Book item)
        {
            Array.Resize(ref arr, arr.Length + 1);
            arr[arr.Length - 1] = item;
        }

        public void GetAll()
        {
            foreach (var item in arr)
            {
                Console.WriteLine(item.Name + " - " + item.Id);
            }
        }
        public Book GetById(int id)
        {
            foreach (var item in arr)
            {
                if (item.Id == id)
                {
                    return item;
                }
            }
            return null;
        }
    }
    #endregion

    #region Generic
    public class DataList<T> where T : BookList
    {
        private T[] datas;
        public DataList()
        {
            datas = [];
        }
        public void Add(T item)
        {
            Array.Resize(ref datas, datas.Length + 1);
            datas[datas.Length - 1] = item;
        }

        public void GetAll()
        {
            foreach (var item in datas)
            {
                if (item is Book book)
                {
                    Console.WriteLine(book.Name + " - " + book.Id);             
                }
                else
                {
                    Console.WriteLine(item);
                }

            }
        }
    }
    #endregion

    #region Operator Overloading
    public class Employee
    {
        public int Count { get; set; }

        public Employee(int count)
        {
            Count = count;
        }

        public static bool operator >(Employee employee, Student student)
        {
            return employee.Count > student.Count;
        }
        public static bool operator <(Employee employee, Student student)
        {
            return employee.Count < student.Count;
        }

    }

    public class Student
    {
        public int Count { get; set; }
        public Student(int count)
        {
            Count = count;
        }

    }
    #endregion

}
