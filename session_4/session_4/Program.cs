using System;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Linq.Expressions;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace session_4
{
    internal class Program
    {
        static void Main(string[] args)
        {

//Question 01:
//Using += with string is inefficient because string is immutable,
//so a new object is created every loop.StringBuilder is faster.
//StringBuilder Example:
//StringBuilder sb = new StringBuilder();
//            for (int i = 1; i <= 5000; i++)
//                sb.Append(i).Append(",");
//            Timing done using Stopwatch to compare both versions.
//            Question 02:
//Ticket pricing calculated using if-else.
//Base price depends on age.
//Weekend(6, 7) adds 10 LE.
//Student discount 20 % applied after surcharge.
//Final price printed to user.
//Question 03:
//Traditional switch and switch expression used instead of if-else chain.
//Question 04:
//Example ternary:
//string type = age >= 18 ? "Adult" : "Minor";
//            Ternary is good for short conditions only.
//            Question 05:
//Password validation using do -while.
//Checks:-Min 8 chars - Uppercase - Digit - No spaces
//Max 5 attempts.
//Prints 'Password accepted!' or 'Account locked'.
//Question 06:
//Array processing using loops:-Print scores < 50 - Stop at first > 90 - Average excluding < 40 - Count grades A, B, C, D, F
        }
    }
}
