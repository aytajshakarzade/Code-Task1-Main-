namespace Task1___2._1
{

    class Product
    {
        public string name;
        public double price;
        public void ShowInfo()
        {
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Price: {price}");
        }
    }
    class Book : Product
    {
        public string author;

        static void Main(string[] args)
        {
            Book book1 = new Book();
            book1.name = "Little Prince";
            book1.price = 12.99;
            book1.author = "Antonie de Saint-Exupery";
            book1.ShowInfo();
            Console.WriteLine($"Author: {book1.author}");
        }
    }
}
