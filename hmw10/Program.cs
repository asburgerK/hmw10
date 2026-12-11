using System;
using System.Collections;
using System.Numerics;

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

    public static bool operator ==(BankAccount a, BankAccount b)
    {
        if (ReferenceEquals(a, b))
            return true;
        if (a is null || b is null)
            return false;
       return a.Equals(b);
    }


    public static bool operator !=(BankAccount a, BankAccount b)
    {
       
        return !(a == b);

    }


    public override bool Equals(object obj)
    {
        if (obj is null)
            return false;
        if (ReferenceEquals(this, obj))
            return true;
        if (obj is not BankAccount other)
            return false;

        return AccountNumber == other.AccountNumber
            && Balance == other.Balance;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(AccountNumber, Balance);
    }


    public override string ToString()
    {
          return $"Account Number: {AccountNumber}, Balance: {Balance}";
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

    public BankAccount GetAccount(int accountNumber)
    {
        return accounts[accountNumber] as BankAccount;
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


     

        var x = f.GetAccount(b);            
        var y = f.GetAccount(c);            
        var z = f.GetAccount(b);            

        Console.WriteLine(x);                                        // ToString
        Console.WriteLine(x == y);                                   // False
        Console.WriteLine(x == z);                                   // True
        Console.WriteLine(x != y);                                   // True
        Console.WriteLine(x.Equals(y));                              // False
        Console.WriteLine(x.Equals(z));                              // True
        Console.WriteLine(x.GetHashCode() == z.GetHashCode());       // True
        Console.WriteLine(x.GetHashCode() == y.GetHashCode());       // False (скорее)
        Console.WriteLine((BankAccount)null == null);
    }
}