namespace Classes
{
    public class Unit
    {
        private float _health;
        private int _damage;
        private float _armor;

        public string Name {  get; }

        public float Health => _health;

        public int Damage { get { return _damage; } set { _damage = 5; } }

        public float Armor { get { return _armor; } set { _armor = 0.6f; } }

        public Unit() : this(name:"Unknown Unit")
        {  
        }

        public Unit(string name) 
        { 
            Name = name; 
           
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
}