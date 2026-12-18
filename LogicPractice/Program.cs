//Day 04

//Sawal: int number = 7; lo, aur check kar ke print karo "Prime" ya "Not Prime"

//int number = 7;
//bool isPrime = true;
//for (int i=2;i<=number-1;i++)
//{
//    if (number % i == 0)
//    {
//        isPrime = false;
//        break;
//    }


//}
//if(isPrime)
//{
//    Console.WriteLine("the number is  prime");
//}
//else
//{
//    Console.WriteLine( "the number is not prime ");
//}



//int number = 1;
//int count = 0;

//for (int i = 2; i <= number - 1; i++)
//{
//    if (number % i == 0)

//    {
//        count = count + 1;
//    }
//}
//if (count == 0)
//{
//    Console.WriteLine("the number is prime");
//}
//else
//{
//    Console.WriteLine("the number is not prime"); ;
//}
//fibnocci series
//int a = 0;
//int b = 1;
//int c;

//for (int i = 1; i <= 10; i++)
//{
//    Console.Write(a + " ");

//    c = a + b;
//    a = b;
//    b = c;

//}

//GCD of 12 AND 18

int a = 12;
int b = 18;
int gcd = 1;

for (int i=1;i<=a;i++)
{
    if(a%i==0 && b%i==0)
    {
        gcd = i;
    }
}
Console.WriteLine( gcd);

