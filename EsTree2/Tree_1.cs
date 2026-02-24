using System;
using System.Collections.Generic;

class Tree_1
{
    public int Valore { get; set; }
    public Tree_1 Sinistra { get; set; }
    public Tree_1 Destra { get; set; }

    public Tree_1(int valore)
    {
        Valore = valore;
        Sinistra = null;
        Destra = null;
    }

    public void StampaLivelli()
    {
        Queue<Tree_1> queue = new Queue<Tree_1>();
        queue.Enqueue(this);

        int livello = 1;

        while (queue.Count > 0)
        {
            int levelSize = queue.Count;

            Console.WriteLine("Livello " + livello + ": ");

            for (int i = 0; i < levelSize; i++)
            {
                Tree_1 current = queue.Dequeue();
                Console.Write(current.Valore + " ");

                if (current.Sinistra != null)
                    queue.Enqueue(current.Sinistra);

                if (current.Destra != null)
                    queue.Enqueue(current.Destra);
            }

            Console.WriteLine();
            livello++;
        }
    }
}