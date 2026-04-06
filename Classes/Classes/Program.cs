namespace Classes
{
    public class Unit
    {
        private float _health;

        public string Name {  get; }

        public float Health => _health;
      
        public Interval Damage { get; }

        public float Armor { get ; }

        public Unit() : this("Unknown Unit", 0, 100)
        {  
        }

        public Unit(string name, int minDamage, int maxDamage)
        { 
            Name = name;
            Damage = new Interval(minDamage, maxDamage);
            Armor = 0.6f;
        }

        public float RealHealth()
        { 
            return Health * (1 + Armor); 
        }

        public bool SetDamage(int value)
        {
                if (Health - value * Armor <= 0f)
                {
                    return true;
                }
                else return false;
        }
    }

    public class Weapon
    {
        public string Name { get; }

        public Interval Damage { get; }

        public float Durability { get; }

        public Weapon(string name, int minDamage, int maxDamage)

        {
            Name = name;
            Durability = 1f;
            Damage = new Interval(minDamage, maxDamage);
        }

        public Weapon(int minDamage, int maxDamage)
        {
            SetDamageParams(minDamage, maxDamage);
        }

        public void SetDamageParams(int minDamage, int maxDamage)
        {
            if (minDamage > maxDamage)
            {
                int temp = minDamage;
                minDamage = maxDamage;
                maxDamage = temp;
                Console.WriteLine("minDamage > maxDamage");
            }

            if (minDamage < 1)
            {
                minDamage = 1;
                Console.WriteLine("Принудительно установлено значение 1");
            }


            if (maxDamage <= 1)
            {
                maxDamage = 10;
            }
        }
    }

    public struct Interval
    {
        private Random _random = new Random();

        public int Min { get; }
        public int Max { get; }

        public double Get()
        {
            return Min + _random.NextDouble() * (Max - Min);
        }

        public Interval(int minValue, int maxValue)
        {
            if (minValue > maxValue)
            {
                int temp = minValue;
                minValue = maxValue;
                maxValue = temp;
                Console.WriteLine("minValue > maxValue");
            }

            if (minValue < 0)
        {
                minValue = 0;
                Console.WriteLine("minValue < 0. Установлено 0");
            }

            if (maxValue < 0)
            {
                maxValue = 0;
                Console.WriteLine("maxValue < 0. Установлено 0");
            }

            if (minValue == maxValue)
            {
                maxValue += 10;
                Console.WriteLine("minValue == maxValue. maxValue увеличен на 10");
            }
        }
    }

    public struct Room
    {
        public Unit Unit;
        public Weapon Weapon;

        public Room(Unit unit, Weapon weapon)
        {
            Unit = unit;
            Weapon = weapon;
        }
    }

    public class Dungeon
    {
        private Room[] rooms;

        public Dungeon()
        {
            Room[] room = new Room[]
            {
                new Room(
                new Unit("Unit 1", 0, 100),
                new Weapon("Weapon 1", 1, 10)
                ),

                new Room(
                new Unit("Unit 2", 0, 150),
                new Weapon("Weapon 2", 5, 15)
                ),

                new Room(
                new Unit("Unit 3", 0, 200),
                new Weapon("Weapon 3", 10, 20)
                ),
            };
        }

        public void ShowRooms()
        {
            for (int i = 0; i < rooms.Length; i++)
            {
                var room = rooms[i];

                Console.WriteLine("Unit of room" +room.Unit);
                Console.WriteLine("Weapon of room" +room.Weapon);
                Console.WriteLine("—");
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Dungeon dungeon = new Dungeon();
            dungeon.ShowRooms();
        }
    }
}