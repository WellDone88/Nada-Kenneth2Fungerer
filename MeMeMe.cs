namespace Nada_Kenneth2
{

    

    internal class MeMeMe

    {
        public void Me()
        {
            var WhoAmI = new
            {
                Name = "Kenneth",
                Age = 37,
                Hobby = "spise bananer",
            };


            Console.WriteLine($"Mitt navn er {WhoAmI.Name}. Jeg er {WhoAmI.Age} år og jeg elsker å {WhoAmI.Hobby}");
        }
        
    }
}
