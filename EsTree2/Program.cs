namespace EsTree2
{
    class Program
    {
        static void Main(string[] args)
        {
            Tree_1 root = new Tree_1(1);

            root.Sinistra = new Tree_1(2);
            root.Destra = new Tree_1(3);

            root.Sinistra.Sinistra = new Tree_1(4);
            root.Sinistra.Destra = new Tree_1(5);

            root.Destra.Sinistra = new Tree_1(6);
            root.Destra.Destra = new Tree_1(7);

            root.StampaLivelli();
        }
    }

}
