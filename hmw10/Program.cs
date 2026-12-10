using System;
using System.Collections;
public class BankAccount
{
    public int accountNumber;
    public double balance { get; }

    internal BankAccount(int accountNumber)
    {
        this.accountNumber = accountNumber;
        balance = 0;
    }

    internal BankAccount(int accountNumber, double balance)
    {
        this.accountNumber = accountNumber;
        this.balance = balance;
    }
}

public class AccountFactory
{
    private Hashtable accounts = new Hashtable();



    public string CreateAccount()
    {
        int accountNumber = accounts.Count + 1;
        BankAccount account = new BankAccount(accountNumber);
        accounts.Add(accountNumber, account);
        return $"Account created successfully. Account Number: {accountNumber}";
    }

    public string CreateAccount(double initialBalance)
    {
        int accountNumber = accounts.Count + 1;
        BankAccount account = new BankAccount(accountNumber, initialBalance);
        accounts.Add(accountNumber, account);
        return $"Account created successfully. Account Number: {accountNumber}, Initial Balance: {initialBalance}";
    }

    public string DeleteAccount(int accountNumber)
    {
        if (accounts.ContainsKey(accountNumber))
        {
            accounts.Remove(accountNumber);
            return $"Account number {accountNumber} deleted successfully.";
        }
        else 
        {
            return $"Account number {accountNumber} does not exist.";
        }
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        AccountFactory accountFactory = new AccountFactory();
        Console.WriteLine(accountFactory.CreateAccount());
        Console.WriteLine(accountFactory.CreateAccount(1000.50));
        Console.WriteLine(accountFactory.DeleteAccount(1));
        Console.WriteLine(accountFactory.DeleteAccount(3));
    }
}