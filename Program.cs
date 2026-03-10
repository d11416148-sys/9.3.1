namespace _9._3._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Test joe = new Test();

            joe.SetGrade(79, 99);

            Console.WriteLine(joe.GetAvg());
        }
    }

    public class Test
    {
        private int grade1;
        private int grade2;

        public void SetGrade(int g1, int g2)
        {
            grade1 = g1;
            grade2 = g2;
        }

        public double GetAvg()
        {
            return (grade1 + grade2) / 2.0;
        }
    }
}
