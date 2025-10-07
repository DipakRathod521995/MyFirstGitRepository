// See https://aka.ms/new-console-template for more information

//find duplicates items in array
using System;
using System.Linq;
using System.Collections.Generic;
Console.WriteLine("-----------------------------------------------------------------");
Console.WriteLine("using Foreachloop");

int[] numbers = { 1, 2, 3, 4, 2, 5, 6, 3, 7, 1, 8, 9, 1 };

Console.WriteLine("Original Array: " + string.Join(", ", numbers));

var duplicates=numbers.GroupBy(p=>p).Where(p=>p.Count()>1).Select(p=>p.Key).ToList();


if (duplicates.Count > 1)
{
    Console.WriteLine($"Duplicate Items in array:");
    foreach (var item in duplicates)
    {
        Console.WriteLine(item);
    }
}
else
{
    Console.WriteLine("No duplicate element find.");
}
Console.WriteLine("-----------------------------------------------------------------");

Console.WriteLine("-----------------------------------------------------------------");
Console.WriteLine("Without using Foreachloop");

int[] numbers1 = { 1, 2, 3, 4, 2, 5, 6, 3, 7, 1, 8, 9, 1 };

Console.WriteLine("Original Array: " + string.Join(", ", numbers));

var duplicates1 = numbers1.GroupBy(p => p).Where(p => p.Count() > 1).Select(p => p.Key).ToList();

if (duplicates.Count > 1)
{
    Console.WriteLine($"Duplicate Items in array:");
    Console.WriteLine(string.Join(Environment.NewLine, duplicates1));
}
else
{
    Console.WriteLine("No duplicate element find.");
}
Console.WriteLine("-----------------------------------------------------------------");

Console.WriteLine("-----------------------------------------------------------------");
Console.WriteLine("Fibonaki Series Program Exmaple:First 10 Digit Factorial find");

int n1=0,n2=1,n3;
Console.Write("Fibonacci Series: " + n1 + " " + n2);

for (int i = 2; i < 10; i++)
{
    n3 = n1 + n2;
    Console.Write(" " + n3);
    n1 = n2;
    n2 = n3;
}
Console.WriteLine("-----------------------------------------------------------------");


Console.WriteLine("-----------------------------------------------------------------");
Console.WriteLine("Factorial Program");

int Factorial(int n)
{
    if (n == 0 || n == 1) return 1;
    else
        return n * Factorial(n - 1);
}

int num = 5;
Console.WriteLine($"Num 5 Factorial is {Factorial(5)}");
Console.WriteLine("-----------------------------------------------------------------");




Console.WriteLine("-----------------------------------------------------------------");
Console.WriteLine("String reverse with using reverse");

string inputStr = "dipak";
string reversedStr =new string(inputStr.Reverse().ToArray());

Console.WriteLine($"Input String: {inputStr}");
Console.WriteLine($"Reversed String: {reversedStr}");

Console.WriteLine("-----------------------------------------------------------------");


Console.WriteLine("-----------------------------------------------------------------");
Console.WriteLine("String reverse without using reverse");

string input = "dipak";
char[] charArray= input.ToCharArray();
string reversed = "";

for (int i = charArray.Length - 1; i >= 0; i--)
{
    reversed += charArray[i];
}
Console.WriteLine($"Input String: {input}");
Console.WriteLine($"Reversed String: {reversed}");

Console.WriteLine("-----------------------------------------------------------------");


Console.WriteLine("-----------------------------------------------------------------");
Console.WriteLine("Check if a string is a palindrome (same forwards and backwards)");

string inputString = "madam";
string reversedinput = new string(inputString.Reverse().ToArray());

if (inputString.Equals(reversedinput, StringComparison.OrdinalIgnoreCase))
    Console.WriteLine($"{inputString} is a Palindrome");
else
    Console.WriteLine($"{inputString} is NOT a Palindrome");
Console.WriteLine("-----------------------------------------------------------------");


Console.WriteLine("-----------------------------------------------------------------");
Console.WriteLine("Count Frequency of Each Character");


string str = "success";
Dictionary<char,int> dict= new Dictionary<char,int>();

foreach (char c in str)
{
    if (dict.ContainsKey(c))
    {
        dict[c]++;
    }
    else
    {
        dict[c] = 1;
    }
}

foreach (var item in dict)
{
    Console.WriteLine($"{item.Key} : {item.Value}");
}


