using System;

   namespace träning_2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Vilken stad är du från?");
            string stad = Console.ReadLine();
            Console.WriteLine("Du är från "  + stad);


            Console.WriteLine("Vad är ditt drömresemål?");
            string resmål = Console.ReadLine();
            Console.WriteLine("Ditt drömmål är "  + resmål);
            Console.WriteLine("Vad är din budget för resan?" + " (Bara siffror)");
            int budget = int.Parse (Console.ReadLine());
            Console.WriteLine("Din budget är "  + budget );
            Console.WriteLine( "Om hur många år vill du resa? " + " (Bara siffror)");
            int år = int.Parse (Console.ReadLine());
            Console.WriteLine("Hur mycket pengar lägger du in varje månad för resan? (Bara siffror)");
            int månad = int.Parse(Console.ReadLine());
            Console.WriteLine("Om " + år + " år har du sparat " + (månad * 12 * år) + " kronor till din resa till " + resmål + "!");
            if (budget <= månad * 12 * år)
                Console.WriteLine("Grattis! Du kommer ha råd att åka på din resa till" + resmål!);
            else if (budget > månad * 12 * år)
                Console.WriteLine("Lol gå jobba, du har inte råd att åka på din drömresa än." + " Du behöver spara " + (budget - månad * 12 * år) + (" för att ha råd"));
            else if (budget < 10000 && budget < 9000)
                Console.WriteLine("Då har du råd med en vecka i Tyskland");
            else if (budget < 9000 && budget < 8000)
                  Console.WriteLine("Då har du råd med en vecka i Polen");
            else if (budget < 8000 && budget < 7000)
                Console.WriteLine("Då har du råd med en Weekend i Norge");
            else if (budget < 7000 && budget < 6000)
                Console.WriteLine("Då har du råd med en Weekend i Köpenhamn ");
            else if (budget < 6000 && budget < 5000)
                Console.WriteLine("stanna bara hemma lil bro");
            else
                Console.WriteLine("Tyvärr har du inte råd med någon resa alls.");





        }
    }
}



