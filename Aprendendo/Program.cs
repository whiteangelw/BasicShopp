using System;

namespace Aprendendo
{
    // Classe para o Item
    public class Item
    {
        public string ItemName { get; private set; }
        public int ItemCost { get; private set; }

        public Item(string itemName, int itemCost)
        {
            ItemName = itemName;
            ItemCost = itemCost;
        }
    }

    // Classe para o Jogador
    public class Player
    {
        public string Name { get; private set; }
        public int Money { get; private set; }

        public Player(string name, int money)
        {
            Name = name;
            Money = money;
        }

        public void SpendMoney(int value)
        {
            Money -= value;
        }

        public bool Buy(Item item)
        {
            if (Money >= item.ItemCost)
            {
                SpendMoney(item.ItemCost);
                return true;
            }
            return false;
        }
    }

    // Classe principal que executa o jogo
    public class Program
    {
        public static void Main(string[] args)
        {
            Player joao = new Player("Joao", 100);
            Item espada = new Item("Espada", 80);

            if (joao.Buy(espada))
            {
                Console.WriteLine($"{joao.Name} comprou a {espada.ItemName}!");
                Console.WriteLine($"Saldo restante: {joao.Money}");
            }
            else
            {
                Console.WriteLine("Dinheiro insuficiente.");
            }
        }
    }
}