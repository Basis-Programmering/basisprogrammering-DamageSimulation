namespace basisprogrammering_DamageSimulation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int health = 100;
            int hits = 0;
            while (health >= 0)
            {
                Console.WriteLine("current health: " + health);
                Console.WriteLine("enter damage to hit player with: ");
                
                int damage = Convert.ToInt32(Console.ReadLine());
                health -= damage;
                Console.WriteLine($"health after hit: {health}");
                hits++;
            }
            Console.WriteLine($"You killed the player with {hits} hits");
        }
    }
}
