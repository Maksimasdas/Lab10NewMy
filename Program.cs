
internal class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Вариант 3. ыполнение задания 1 вариант 3 Создать новый массив из всех чисел, кратных 3. Вывести с начала\r\nмассива все числа до первого, кратного 3");
        int[] numbers = new int[30];
        Random random = new Random();
        Console.WriteLine("создаем массив из 30 рандомных чисел");
        for (int i = 0; i < numbers.Length; i++)
        {
            //numbers[i] = random.Next(-10, 11) * 3;
            numbers[i] = random.Next(-10, 11);
            Console.Write($"{numbers[i]} ");
        }
        /*var result1 = from n in numbers //это вариант первый
                      where n % 3 == 0
                      select n;
        */
        var result1 = numbers.Where(n => n % 3 == 0); //способ через агрегатор
        Console.WriteLine("\nновый массив из чисел кратных 3\n");
        Print(result1);

        var result2 = numbers.TakeWhile(n=> n % 3 != 0);

        Console.WriteLine("\nВывести с начала массива все числа до первого, кратного 3");
        Print(result2);




        Console.ReadKey();
    }

    static void Print(IEnumerable<int> result1)
    {
        foreach(var item in result1)
        {
            Console.Write($"{item} ");
        }
    }
}