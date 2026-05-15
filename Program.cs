namespace choix_forcé;

class Program
{
    static void Main(string[] args)
    {
        int note;
        do
        {
            Console.WriteLine("entrez un note entre 0 et 10 ");
            note = Convert.ToInt32(Console.ReadLine());
           
            if(note <0 || note >10)
            {
                Console.WriteLine("Erreur ! la note doit etre entre 0 et 10");
            }
        } while(note < 0 || note >10);
        Console.WriteLine("Merci ! Note enregistré " + note);
             
    }
}
