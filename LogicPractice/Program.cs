//Day 03
//6203 ulta karna ha 

//int number = 6203;
//int reverse =0;
//while (number > 0)
//{
//    int lastDigit = number % 10;
//    reverse = reverse * 10 + lastDigit;
//        number /= 10;
//}
//Console.WriteLine( reverse);

//Sawal 1: number mein kitne zero hain?
//int number = 50407;
//Output: Zeros = 2

//int number = 50407;
//int count = 0;
//while(number>0)
//{
//    int lastDigit = number % 10;
//    if(lastDigit==0)
//    {
//        count ++;
//    }
//    number /= 10;
//}
//Console.WriteLine( "Zeros="+count);

//pehla digit(sab se aage wala)
//int number = 7392;
//output: first digit = 7
//int number = 7392;
//int firstdigit = number;

//while (number >= 10)
//{
//    number = number / 10;

//}
//firstdigit = number;
//console.writeline(firstdigit );

//int number = 105;
//int firstDigt = 0;
//while(number>=10)
//{
//    number /= 10;
//}
//firstDigt = number;
//Console.WriteLine( firstDigt);

//Sawal 3: pehle aur aakhri digit ka sum (mix)
//int number = 7392;

//int number =105;
//int sum = 0;
//int lastDigit = number % 10;
//sum = lastDigit;
//while(number>=10)
//{
//    number /= 10;
//}
//sum = sum + number;
//Console.WriteLine( "sum="+sum);
//for (int row = 1; row <= 3; row++)
//{
//    for (int col = 1; col <= row; col++)
//    {
//        Console.Write( "*");     // Write → star saath saath, ek hi line mein
//    }
//    Console.WriteLine( );

//}
//nested loop


for (int i=1;i<=5;i++)
{
    for (int j=1;j<=i;j++)
    {
        Console.Write( i);
    }
    Console.WriteLine( );
}
