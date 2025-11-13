namespace BankAccount
{
    internal class Program
    {
        public static void Main()
        {
            BankAccount stevesAccount = new BankAccount(.005M, "00001", 75.00M, "1234");

            Console.WriteLine(stevesAccount.GetBalance("1234"));

            Console.WriteLine(stevesAccount.GetBalance("9876"));




        }
    }
}
