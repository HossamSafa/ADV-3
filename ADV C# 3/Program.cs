namespace ADV_C__3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LibraryEngine engine = new LibraryEngine();

            engine.AddBook(new Book("9781617294532", "C# in Depth", "Jon Skeet", new DateTime(2019, 3, 23), 45.00m));
            engine.AddBook(new Book("9781484279563", "Pro ASP.NET Core", "Adam Freeman", new DateTime(2020, 6, 10), 50.00m));
            engine.AddBook(new Book("9780132350884", "Clean Code", "Robert Martin", new DateTime(2008, 8, 11), 37.50m));
            engine.AddBook(new Book("9780135957059", "The Pragmatic Programmer", "Andy Hunt", new DateTime(2019, 9, 13), 42.00m));

            engine.DisplayBooks();


            engine.CaseA_UserDefinedDelegate();
            engine.CaseB_BCLPredicate();
            engine.CaseC_AnonymousMethod();
            engine.CaseD_LambdaExpression();

        }
    }
}
