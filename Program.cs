namespace Encapsulation
{
     class Program
    {
        static void Main(string[] args)
        {
            School s = new School();
            try
            {
                s.SetName(101); // This will throw an exception
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
			}
            var product = new Product(100, 10);
            Console.WriteLine(product.FinalPrice);
            var bank = new Bank("1234", 1000);
            Console.WriteLine(bank.Withdraw("1234", 200)); // Should succeed
            Console.WriteLine(bank.GetBalance("1234")); // Should show balance
		}
    }
}
