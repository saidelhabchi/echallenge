namespace echallenge
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var result = Result.getAllowedRequests(new List<int> { 1, 1, 1, 2, 2, 2 }, new List<int> { 1, 10, 20, 30, 40, 50 }, 2);
            Console.WriteLine(string.Join(", ", result));
        }
    }
}
