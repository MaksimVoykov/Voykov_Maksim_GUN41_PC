namespace Classes.GetRealHealth
{
    public class GetRealHealth
    {
        private float healh;
        public float armor;
        public float getrealhealth;
        public GetRealHealth (float h, float a)
        {
            getrealhealth = health * (1f + armor);
        }
    }
}
