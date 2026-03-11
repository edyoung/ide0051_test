using System.Text;

Console.WriteLine("Hello, World!");

public static class ExceptionExtensions
{
    // IDE0051 reported for this method
    private static string Foo() { return "foo"; }

    extension(Exception e)
    {
        public string FullStackTrace()
        {
            return Foo();
        }
    }    
}