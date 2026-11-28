using System;

public class BankAccount
{
    protected double balance;
    private string accNo;

    public BankAccount(string accNo, double balance)
    {
        this.accNo = accNo;
        this.balance = balance;
    }

    public virtual void calculateInterest()
    {
        Console.WriteLine($"[BankAccount] Generic interest (2%): {balance * 0.02}");
    }

    public static void bankPolicy()
    {
        Console.WriteLine("[BankAccount] General bank rules: KYC mandatory, minimum balance required.");
    }

   
    public void accountNumber()
    {
        Console.WriteLine($"[BankAccount] Account Number: {accNo}");
    }

    private void calculateServiceCharge()
    {
        Console.WriteLine("[BankAccount] Service charge: Rs. 100");
    }

    public void showCharges() => calculateServiceCharge();
}

public class SavingsAccount : BankAccount
{
    public SavingsAccount(string accNo, double balance) : base(accNo, balance) { }

    public override void calculateInterest()
    {
        Console.WriteLine($"[SavingsAccount] Savings interest (4%): {balance * 0.04}");
    }

    public new static void bankPolicy()
    {
        Console.WriteLine("[SavingsAccount] Savings rules: max 6 withdrawals per month.");
    }

    // Task 2: uncommenting this causes a compile-time error
    // public override void accountNumber() { }

    // Task 3: a brand-new, independent method
    private void calculateServiceCharge()
    {
        Console.WriteLine("[SavingsAccount] Service charge: Rs. 50");
    }

    public void showSavingsCharges() => calculateServiceCharge();
}

class Program
{
    static void Main()
    {
        BankAccount acc = new SavingsAccount("SB1001", 10000);
        SavingsAccount sav = new SavingsAccount("SB1002", 20000);

        Console.WriteLine("--- BankAccount reference -> SavingsAccount object ---");
        acc.calculateInterest();      
        BankAccount.bankPolicy();    
        acc.accountNumber();
        acc.showCharges();           

        Console.WriteLine("\n--- SavingsAccount reference ---");
        sav.calculateInterest();      
        SavingsAccount.bankPolicy();  
        sav.accountNumber();
        sav.showSavingsCharges();    
    }
}