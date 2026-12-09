namespace OOPPrinciples
{
    public class BankAccount
    {
        // TODO 1: private string accountNumber; private double balance;
        private string _accountNumber;
        private double _balance;
        
        // TODO 2: constructor taking accountNumber and opening balance (validate balance)
        public BankAccount(string accountNumber, double openingBalance)
        {
            this._accountNumber = accountNumber;
            if (openingBalance <=0)
            {
                Console.WriteLine("Opening balance must be positive. Default balance is 0.");
                _balance = 0;
            }
            else
            {
                _balance = openingBalance;
            }
        }

        // TODO 3: public string AccountNumber { get; }
        public string AccountNumber { get {return _accountNumber;}}
        // TODO 4: public double Balance { get; private set; } with validation in set
        public double Balance
        {
            get {return _balance;}
            private set
            {
                if (value<=0)
                {
                    Console.WriteLine("Balance must be positive.");
                }
                else
                {
                    _balance = value;
                }
            }
        }

        // TODO 5: Deposit(double amount) and Withdraw(double amount) with checks
        public void Deposit(double amount)
        {
            if (amount<=0)
            {
                Console.WriteLine("Please enter a valid amount to deposit.");
                return;
            }
            _balance = _balance + amount;
            Console.WriteLine($"Amount {amount:C}{amount}  deposited. New balance:  {amount:C}{_balance}");
            return;
        }
        public void Withdraw(double amount)
        {
            if (amount<=0)
            {
                Console.WriteLine("Please enter a valid amount to withdraw.");
                return;
            }
            if (_balance < amount)
            {
                Console.WriteLine("Insufficient Amount.");
                return;
            }
            _balance = _balance - amount;
            Console.WriteLine($"{amount:C}{amount} Deducted from your balance. New balance: {amount:C}{_balance}");
        }
    }
}