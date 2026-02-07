                       ClassTask
 
Task1

int n;
int max = int.MinValue;
for(; ;)
{
    n = Convert.ToInt32(Console.ReadLine());
    if(n == 0)break;
    if(n>max)
    {
        max=n;
    }
}
Console.WriteLine(max);


Task2
   
   int a = Convert.ToInt32(Console.ReadLine());
   int n = Convert.ToInt32(Console.ReadLine());

   int cnt=1;
   for(int i=1; i<=n; i++)
   {
    cnt = cnt + a * i;
   }
   Console.WriteLine(cnt);


Task3

int sum = 0;
int prev = -1;

while (true)
{
    int a = Convert.ToInt32(Console.ReadLine());

    if (prev == 0 && a == 0)
    {
        break;
    }

    sum += a;
    prev = a;
}

Console.WriteLine(sum);


Task4

int n = Convert.ToInt32(Console.ReadLine());
int[] a = new int[n];

for (int i = 0; i < n; i++)
{
    a[i] = Convert.ToInt32(Console.ReadLine());
}

bool sameSign = false;

for (int i = 0; i < n - 1; i++)
{
    if (a[i] > 0 && a[i + 1] > 0 || a[i] < 0 && a[i + 1] < 0)
    {
        sameSign = true;
        break;
    }
}

if (sameSign)
{
    Console.WriteLine("YES");
}
else
{
    Console.WriteLine("NO");
}





Task5

int n = Convert.ToInt32(Console.ReadLine());
int[] a = new int[n];

for (int i = 0; i < n; i++)
{
    a[i] = Convert.ToInt32(Console.ReadLine());
}

bool found = false;

for (int i = 0; i < n; i++)
{
    for (int j = i + 1; j < n; j++)
    {
        if (a[i] == a[j])
        {
            Console.Write(a[i] + " ");
            found = true;
            break; // avoid printing same element multiple times
        }
    }
}

if (!found)
{
    Console.WriteLine("No repeating elements");
}


    

                 Hometask


Task1

int x = Convert.ToInt32(Console.ReadLine());

if (x < 100)
{
    Console.WriteLine(x * 0.05);
}
else if (x <= 200)
{
    Console.WriteLine(x * 0.07);
}
else
{
    Console.WriteLine(x * 0.10);
}

Task2

int n = Convert.ToInt32(Console.ReadLine());
int[] a = new int[n];

long product = 1;

for (int i = 0; i < n; i++)
{
    a[i] = Convert.ToInt32(Console.ReadLine());
    product = product * a[i];
}

Console.WriteLine(product);
 

 Task4

int n = Convert.ToInt32(Console.ReadLine());
int[] a = new int[n];

for (int i = 0; i < n; i++)
{
    a[i] = Convert.ToInt32(Console.ReadLine());
}

for (int i = 0; i < n; i++)
{
    bool repeat = false;

    for (int j = 0; j < n; j++)
    {
        if (i != j && a[i] == a[j])
        {
            repeat = true;
            break;
        }
    }

    if (!repeat)
    {
        Console.Write(a[i] + " ");
    }
}


Task5

int n = Convert.ToInt32(Console.ReadLine());
int[] a = new int[n];

int min = int.MaxValue;
int index = 0;

for (int i = 0; i < n; i++)
{
    a[i] = Convert.ToInt32(Console.ReadLine());

    if (a[i] < min)
    {
        min = a[i];
        index = i;
    }
}

Console.WriteLine(index);



Task8

int n = Convert.ToInt32(Console.ReadLine());
int[] a = new int[n];

for (int i = 0; i < n; i++)
{
    a[i] = Convert.ToInt32(Console.ReadLine());
}

for (int i = 0; i < n; i++)
{
    if (a[i] % 2 != 0)
    {
        Console.Write(i + " ");
    }
}

