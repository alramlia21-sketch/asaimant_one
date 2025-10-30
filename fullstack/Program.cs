int x = Convert.ToInt32(Console.ReadLine());

int []c = new int [x];
for (int i = 0; i < x; i++)
{
    int a = Convert.ToInt32(Console.ReadLine());

    c[i] = a;
}
int max = c[0];
int min = c[0];
for (int i = 1; i < x; i++)
{
    if (c[i] > max)
    {
        max = c[i];
    }
     if(c[i] < min)
    {
        min = c[i];
    }
}
Console.WriteLine("Maximum value: " + max);
Console.WriteLine("Minimum value: " + min);