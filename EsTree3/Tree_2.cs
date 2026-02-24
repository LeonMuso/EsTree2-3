using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsTree3
{
    class Tree_2
    {
        public string Valore { get; set; }
        public List<Tree_2> Figli { get; set; }

        public Tree_2(string valore)
        {
            Valore = valore;
            Figli = new List<Tree_2>();
        }

        public void AddChild(Tree_2 child)
        {
            Figli.Add(child);
        }

        public void StampaLivelli()
        {
            Queue<Tree_2> queue = new Queue<Tree_2>();
            queue.Enqueue(this);

            int livello = 1;

            while (queue.Count > 0)
            {
                int levelSize = queue.Count;

                Console.WriteLine("Livello " + livello + ": ");

                for (int i = 0; i < levelSize; i++)
                {
                    Tree_2 current = queue.Dequeue();
                    Console.Write(current.Valore + " ");

                    foreach (Tree_2 child in current.Figli)
                    {
                        queue.Enqueue(child);
                    }
                }

                Console.WriteLine();
                livello++;
            }
        }
    }
}

