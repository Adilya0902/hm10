namespace hm10;
internal class BankAccount
{
    public int AccountNumber { get; }
    public decimal Balance { get; private set; }
    internal BankAccount(int accountNumber)
    {
        AccountNumber = accountNumber;
        Balance = 0;
    }

    public void Deposit(decimal amount) => Balance += amount;
    public void Withdraw(decimal amount) => Balance -= amount;

    public override string ToString()
    {
        return $"Счет №{AccountNumber}, Баланс: {Balance}";
    }
}