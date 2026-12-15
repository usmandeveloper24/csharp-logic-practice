//ek number: reverse mein abhi 7 hai, naya digit 3 aaya. Khali seat banao, phir bharo. Kya bana?

int number = 73;
int lastDigit;
int reverse = 0;

while(number>0)
{
    lastDigit = number % 10;
    reverse = reverse * 10 + lastDigit;
    number = number / 10;
}
Console.WriteLine( reverse);