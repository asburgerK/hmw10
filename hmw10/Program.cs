using System;
using System.Collections;
using BankSolution;

namespace hnw10
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var f = new AccountFactory();
            int a = f.CreateAccount();
            int b = f.CreateAccount(500);
            f.CloseAccount(a);
            int c = f.CreateAccount();
        }
    }
}