////ek number: reverse mein abhi 7 hai, naya digit 3 aaya. Khali seat banao, phir bharo. Kya bana?

//int number = 73;
//int lastDigit;
//int reverse = 0;

//while(number>0)
//{
//    lastDigit = number % 10;
//    reverse = reverse * 10 + lastDigit;
//    number = number / 10;
//}
////Console.WriteLine( reverse);
///

//int number = 234; ke digits ka product (multiply) nikalo, while loop se.

//int number = 234;
//int product = 1;

//while(number>0)
//{
//    int lastDigit = number % 10;
//    product = product * lastDigit;
//    number /= 10;
//}
//Console.WriteLine("product="+product);



//Digit pattern, Sawal 2: sab se bara digit
//int number = 4825; ka sab se bara digit nikalo.
//Output: Largest = 8

//int number = 4825;
//int largestDigit=0;

//while(number>0)
//{
//    { 

//    int lastDigit = number % 10;

//    if (lastDigit > largestDigit)
//        largestDigit =  lastDigit;
//    }
//    number /= 10;


//}
//Console.WriteLine( largestDigit);


//int number = 4825;
//Output: Even digits = 2(4 aur 8)
//Sawal 3: kitne digits even hain

//int number = 4825;
//int count = 0;

//while (number>0)
//{
//    int lastDigit = number % 10;
//    if(number%2==0)
//    {
//        count++ ;
//    }
//    number /= 10;
//}
//Console.WriteLine( "even digits="+count);

//Sawal 4: palindrome number
//int number = 121;, kya yeh ulta kar ke bhi wahi hai?

//int number = 121;
//int originalnumber=121;
//int reverse = 0;
//while(number>0)
//{
//    int lastDigit = number % 10;

//    reverse = reverse *10 + lastDigit;
//    number /= 10;
//}
//if(reverse==originalnumber)
//{
//    Console.WriteLine( "the given number is palindrome");
//}
//else
//{
//    Console.WriteLine( "the given number is not palindrome");
//}

//int number = 1221;
//int originalnumber = number;
//int reverse = 0;
//while (number > 0)
//{
//    int lastDigit = number % 10;

//    reverse = reverse * 10 + lastDigit;
//    number /= 10;
//}
//if (reverse == originalnumber)
//{
//    Console.WriteLine("the given number is palindrome");
//}
//else
//{
//    Console.WriteLine("the given number is not palindrome");
//}

//rmstrong number(aakhri, thoda bara)
//153 ek Armstrong number hai, kyunke har digit ka cube (digit × digit × digit) jorne par wahi number wapas aata hai:

int number = 153;
int originalNumber = number;
int sum = 0;
int cube=0;

while(number>0)
{
    int lastDigit = number % 10;
    cube = lastDigit * lastDigit * lastDigit;
    sum = sum + cube;
    number /= 10;
    

}
if (sum == originalNumber)
{
    Console.WriteLine("153 is Armstong");
}
else
{
    Console.WriteLine("153 is not armstong");
}

