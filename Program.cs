namespace Audit
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Auditor auditor = new Auditor("Jane Doe", "(123) 456-7890");
            Business business = new Business("Things Enterprise", "100 1st St, New York, NY", auditor);
            business.displayBusiness();
        }
    }

    class Auditor
    {
        public string name { get; set; }
        public string phone { get; set; }

        public Auditor(string n, string p)
        {
            name = n;
            phone = p;
        }
    }

    class Business
    {
        public string name { get; set; }
        public string address { get; set; }
        public Auditor auditor { get; set; }

        public Business(string n, string a, Auditor aud)
        {
            name = n;
            address = a;
            auditor = aud;
        }
        public void displayBusiness()
        {
            Console.WriteLine("Business Name: " + name);
            Console.WriteLine("Business Address: " + address);
            Console.WriteLine("Auditor Name: " + auditor.name);
            Console.WriteLine("Auditor Phone Number: " + auditor.phone);
        }


    }
}
