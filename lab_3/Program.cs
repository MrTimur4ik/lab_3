
Console.WriteLine("введите 1 для while или 2 для for");
int vibor = Convert.ToInt32(Console.ReadLine());


if (vibor == 1)
{
    Console.WriteLine("Введите число x");
    int konech = Convert.ToInt32(Console.ReadLine());

    int sum = 0;
    int pervoe = 3;

    while (pervoe <= konech)
    {
        sum += pervoe;

        pervoe += 2;
    }

    Console.WriteLine(sum);
}



if  (vibor == 2)
{
    Console.WriteLine("Введите число x");
    int konech = Convert.ToInt32(Console.ReadLine());

    int sum = 0;

    for (int pervoe = 3; pervoe <= konech; pervoe += 2)
    {
        sum += pervoe;
    }

    Console.WriteLine(sum);

}