namespace Classes
{
    using Classes.GetRealHealth;
    public class Unit
    {
        public string name;
        private float healh;
        public int damage;
        public float armor;
     
        public Unit(string n, float h, int d, float a) 
        { 
            name = "Unknown Unit"; 
            healt = h;
            damage = 5;
            armor = 0.6f;
        }
    }
}