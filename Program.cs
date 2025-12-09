namespace RemoveItemFromList
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            List<int> numberList = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            Console.WriteLine("The current list of numbers is: " + (string.Join(", ", numberList)));
            numberList.Remove(1);
            Console.WriteLine("The updated list of numbers is: " + (string.Join(", ", numberList)));

        }
    }
}
