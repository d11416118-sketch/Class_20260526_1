namespace _1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            IName p1 = new Person();

            Console.WriteLine(p1.GetName());

            Console.WriteLine(p1.GetData());

            Console.WriteLine(p1.GetGroup());

            //Console.WriteLine(p1.GetNumber());
            */



            
            Person p1 = new Person();

            Console.WriteLine(p1.GetName());
            IGroup g1 = p1;
            Console.WriteLine(g1.GetGroup());
            IData d1 = p1;
            Console.WriteLine(d1.GetData());
            
           

            

            


        }
    }
}
