using System;

namespace MemberClassProjectOne
{
    internal class PlaneTicket
    {
        private string origin;
        private string destination;
        private int cost;
        private string currency;

        public string Origin
        {
        get { return origin; }
        set { origin = value; }
        }

        public string Destination
        {
        get { return destination; }
        set { destination = value; }
        }

        public int Cost
        {
        get { return cost; }
        set { cost = value; }
        }

     public string Currency
        {
        get { return currency; }
        set { currency = value; }
        }

        public void PrintSummary()
        {
            if (currency == "USD")
            {
            int rupiah = cost * 15000;
            Console.WriteLine($"Convert to Rupiah: {rupiah} ");
            }
            else if (currency == "IDR")
            {
            int dolar = cost / 15000;
            Console.WriteLine($"Convert to Dolar: {dolar}");
            }
        Console.WriteLine();
        }
    }
}
