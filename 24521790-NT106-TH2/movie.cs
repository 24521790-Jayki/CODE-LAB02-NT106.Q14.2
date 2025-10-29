using System;

namespace _24521790_NT106_TH2
{
    [Serializable]
    public class Movie
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public string Room { get; set; }
        public int Sold { get; set; }
        public int Remaining { get; set; }

        public double Revenue { get; private set; }

        public int TotalTickets => Sold + Remaining;

        public void CalculateRevenue()
        {
            Revenue = Sold * Price;
        }
    }
}
