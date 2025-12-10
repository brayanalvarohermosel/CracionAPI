namespace HerosAndVillans.Models
{
    public class Hero
    {
        public int id { get; set; }
        public string nombre { get; set; } = string.Empty;
        public string alias { get; set; } = string.Empty;
        public string SuperPower { get; set; } = string.Empty;
        public bool IsHero { get; set; }
    }
}