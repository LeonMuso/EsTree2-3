namespace EsTree3
{
    internal class Program
    {
        static void Main(string[] args)
        {
                    Tree_2 root = new Tree_2("A");

                    Tree_2 b = new Tree_2("B");
                    Tree_2 c = new Tree_2("C");
                    Tree_2 d = new Tree_2("D");

                    root.AddChild(b);
                    root.AddChild(c);
                    root.AddChild(d);

                    b.AddChild(new Tree_2("E"));
                    b.AddChild(new Tree_2("F"));

                    d.AddChild(new Tree_2("G"));

                    root.StampaLivelli();
                
            
    }
    }
}
