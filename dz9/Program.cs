namespace dz9
{
    internal class Program
    {
        static void Main()
        {
            for (int i = 1; i <= 12; i++)
            {
                try
                {
                    new WebinarUser("User" + i);
                }
                catch
                {
                }
            }

            Player p = new Player("Knight", 10);

            Item sword = new Item("Sword", 5, 120, 10);
            Item shield = new Item("Shield", 3, 80, 15);
            Item potion = new Item("Potion", 1, 25, 1);

            p.AddItem(sword);
            p.AddItem(shield);
            p.AddItem(potion);

            System.Console.WriteLine("Общий вес: " + p.GetTotalWeight());
            System.Console.WriteLine("Общая стоимость: " + p.GetTotalPrice());

            Item[] found = p.FindItems(3, 25);

            System.Console.WriteLine("Найденные предметы:");
            for (int i = 0; i < found.Length; i++)
            {
                if (found[i] != null)
                {
                    System.Console.WriteLine(found[i].Name);
                }
            }
        }


        public class WebinarUser
        {
            private static int freeSpots = 10;

            public string Name { get; private set; }

            public WebinarUser(string name)
            {
                if (!HasFreeSpots())
                {
                    System.Console.WriteLine("Места закончились, '" + name + "' не зарегистрирован");
                    throw new System.Exception("Нет мест");
                }

                Name = name;
                freeSpots--;

                System.Console.WriteLine("'" + name + "' зарегистрирован. Осталось мест: " + freeSpots);
            }

            private static bool HasFreeSpots()
            {
                return freeSpots > 0;
            }
        }


        public class Item
        {
            public string Name { get; set; }
            public int Level { get; set; }
            public int Price { get; set; }
            public int Weight { get; set; }

            public Item(string name, int level, int price, int weight)
            {
                Name = name;
                Level = level;
                Price = price;
                Weight = weight;
            }
        }

        public class Player
        {
            public string Name { get; set; }
            public Item[] Inventory { get; set; }

            private int count = 0; 

            public Player(string name, int size)
            {
                Name = name;
                Inventory = new Item[size];
            }

            public void AddItem(Item item)
            {
                if (count >= Inventory.Length)
                {
                    System.Console.WriteLine("Инвентарь заполнен!");
                    return;
                }

                Inventory[count] = item;
                count++;

                System.Console.WriteLine("Предмет " + item.Name + " добавлен.");
            }

            public void RemoveItem(string name)
            {
                for (int i = 0; i < count; i++)
                {
                    if (Inventory[i].Name == name)
                    {
                        System.Console.WriteLine("Предмет " + name + " удалён.");

                        for (int j = i; j < count - 1; j++)
                        {
                            Inventory[j] = Inventory[j + 1];
                        }

                        Inventory[count - 1] = null;
                        count--;
                        return;
                    }
                }

                System.Console.WriteLine("Предмет " + name + " не найден.");
            }

            public int GetTotalWeight()
            {
                int total = 0;
                for (int i = 0; i < count; i++)
                {
                    total += Inventory[i].Weight;
                }
                return total;
            }
            public int GetTotalPrice()
            {
                int total = 0;
                for (int i = 0; i < count; i++)
                {
                    total += Inventory[i].Price;
                }
                return total;
            }

            public Item[] FindItems(int level, int price)
            {
                Item[] result = new Item[count];
                int k = 0;

                for (int i = 0; i < count; i++)
                {
                    if (Inventory[i].Level == level || Inventory[i].Price == price)
                    {
                        result[k] = Inventory[i];
                        k++;
                    }
                }

                return result;
            }
        }
    }
}
