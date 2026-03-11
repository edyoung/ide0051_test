using System.Text;

namespace Foo;
public static class ExceptionExtensions
{
    // max text size for stacktrace per an exception
    public const int SizeLimit = 2048;

    private static string Foo() { return "foo"; }

    extension(Exception e)
    {
        public string FullStackTrace()
        {
            return Foo();
        }
    }    
}