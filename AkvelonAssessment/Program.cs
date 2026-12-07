namespace AkvelonAssessment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                FizzBuzzDetector fizzBuzzDetector = new();
                var res = fizzBuzzDetector.GetOverlappings("Mary had a little lamb Little lamb, little lamb Mary had a little lamb It's fleece was white as snow");
                Console.WriteLine(res);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

        }
    }
}
