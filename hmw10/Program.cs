using System;
using System.Collections;

public class BankAccount
{
    public int AccountNumber { get; }
    public double Balance { get; }

    internal BankAccount(int accountNumber)
    {
        AccountNumber = accountNumber;
        Balance = 0;
    }

    internal BankAccount(int accountNumber, double balance)
    {
        AccountNumber = accountNumber;
        Balance = balance;
    }
}

public class AccountFactory
{
    private Hashtable accounts = new Hashtable();
    private int nextAccountNumber = 1;   

    public int CreateAccount()
    {
        int number = nextAccountNumber++;
        accounts.Add(number, new BankAccount(number));
        return number;
    }

    public int CreateAccount(double initialBalance)
    {
        int number = nextAccountNumber++;
        accounts.Add(number, new BankAccount(number, initialBalance));
        return number;
    }

    public bool CloseAccount(int accountNumber)
    {
        if (!accounts.ContainsKey(accountNumber))
            return false;

        accounts.Remove(accountNumber);
        return true;
    }
}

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