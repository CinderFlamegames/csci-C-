namespace CafeC__2
{
    internal class Program
    {
        List<string> produce = new List<string>();
        List<int> ammount = new List<int>();
        List<int> price = new List<int>();
        static void Main(string[] args)
        {
            Console.WriteLine(MenueText());
            string input = Console.ReadLine();
            if (input == "1") ;
            {
                Add();
            }
        }
        public static string MenueText()
        {
            String menu = "";


            menu += "1. add to cart\n";

            menu += "2. remove from cart\n";

            menu += "3. show cart\n";

            menu += "4. checkout\n";

            menu += "5. save my cart\n";

            menu += "6. exit program\n";


            return menu;
        }


        public static string frontmenue()
        {
            String foods = "";

            foods += "                     \n";

            foods += "1. capuchino     2.00\n";

            foods += "2. esspesso      4.00\n";

            foods += "3. bagle         3.50\n";

            foods += "4. salad         1.50\n";

            foods += "5. black coffee  1.00\n";

            foods += "6. pasta         4.50\n";


            return foods;

        }
        public static void Add()
        {
            Console.WriteLine(frontmenue());

        }
    }

}
