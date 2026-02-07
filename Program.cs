namespace ArraysDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());
            int k = int.Parse(Console.ReadLine());
            int[]a= new int[n];
            a[0] = 1;
            for (int i = 1; i < n; i++)
            {
                if (i < k)
                {
                    int sum = 0;
                    for (int j = 0; j <= i-1; j++)
                    {
                        sum += a[j];
                    }
                    a[i] = sum;
                }
                else
                {
                    int sum = 0;
                    for (int j = i-k; j <= i - 1; j++)
                    {
                        sum += a[j];
                    }
                    a[i] = sum;
                }
            }
            Console.WriteLine(String.Join(' ',a));
        }
    }
}
