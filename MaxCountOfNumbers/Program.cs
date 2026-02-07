namespace MaxCountOfNumbers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] a = Console.ReadLine().Split().Select(int.Parse).ToArray();
            //Dictionary<int,int> d =new Dictionary<int,int>();
            //foreach (int item in a)
            //{
            //    if(d.ContainsKey(item)) d[item]++;
            //    else d[item] = 1;
            //}
            //foreach (var item in d)
            //{
            //    Console.WriteLine($"{item.Key} -- {item.Value}");
            //}
            //var f = d.OrderByDescending(x => x.Value).Take(1).ToList();
            //Console.WriteLine(f[0].Key);

            int[] c = new int[65535];
            int[] row = new int[65535];//ред на постъпване като вход
            int next = 1;//кой по ред е постъпил
            foreach (var item in a)
            {
                c[item]++;
               if(row[item]==0) row[item] = next++;
            }
            int maxCount = int.MinValue;
            
            for (int i = 0; i < c.Length; i++)
            {
                if (c[i] > maxCount)
                {
                    maxCount = c[i];
                    //stoynost = i;
                }
            }
            List<int> maximalniIndexi= new List<int>();
            for (int i = 0; i < c.Length; i++)
            {
                if (c[i] == maxCount) maximalniIndexi.Add(i);
            }
            int stoynost=0;
            int minPostapil = int.MaxValue;
            foreach (var index in maximalniIndexi)//2 7 10
            {
                if (row[index] < minPostapil)
                {
                    minPostapil = row[index];
                    stoynost = index;
                }
            }
           

            Console.WriteLine($"{stoynost}");
        }
    }
}
