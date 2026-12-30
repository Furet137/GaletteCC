namespace GaletteCC.Api.Models
{
    public class Cat
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int Rarity { get; set; }


        public int Weight()
        {
            int x = 0;
            switch (Rarity)
            {
                case 1:
                    x = 1;
                    break;
                case 2:
                    x = 2;
                    break;
                case 3:
                    x = 3;
                    break;
                case 4:
                    x = 4;
                    break;
                default:
                    break;
            }
            return x;

        }
    }
}
