//Programme : Game Shop
//Creator : Mia Lassine 107B
//Date : 02/12/2026

namespace GameShop;
/*
    CONSIGNES
    Créer trois tableaux : 
        1. gameNames
        2. gamePrices
        3. stockAmounts
    
    Remplir ces tableaux avec des informations pour 4 jeux
    Afficher chaque jeu, leur prix et les quantités en stock
    Demander à l'utilisateur quel jeu il souhaite acheter
    Lui demander ensuite combien il souhaite de copies du jeu
    Vérifier le stock et l'argent du joueur pour finaliser l'achat
    Une fois l'achat effectué, afficher le montant total dépensé et le nouveau stock restant du jeu concerné
    Quand il y a un problème (pas assez d'argent ou de stock), afficher un message d'erreur
*/
class Program
{
    static void Main(string[] args)
    {
        string[] gameNames = { "Minecraft", "Mario Bros", "Super Smash Bros", "Mario Kart 8" };
        int[] gamePrices = {24, 30, 18, 45};
        int[] stockAmount = {5, 1, 0, 8};

        int userMoney = 200;
        int userGameNumberAnswer = 0;
        int userGameAnswer = 0;

        for (int i = 0; i < gameNames.Length; i++)
        {
            Console.WriteLine("----------------------------------------------------------------------");
            Console.WriteLine("[" + (i + 1).ToString() + "]. " + "Jeu : " + gameNames[i] + " - Prix : " + gamePrices[i] + " - Stock : "  + stockAmount[i]);
        }
        Console.WriteLine("----------------------------------------------------------------------");
        Console.Write("Quel jeu souhaitez-vous acheter ? (1 - 4) : ");
        userGameAnswer = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("----------------------------------------------------------------------");
        Console.Write("En combien d'exemplaires ? : ");
        userGameNumberAnswer = Convert.ToInt32(Console.ReadLine());

        if (userMoney > (gamePrices[userGameAnswer - 1] * userGameNumberAnswer) && stockAmount[userGameAnswer - 1] > userGameNumberAnswer)
        {
            Console.WriteLine("----------------------------------------------------------------------");
            userMoney -= (gamePrices[userGameAnswer - 1] * userGameNumberAnswer);
            Console.WriteLine("Achat effectué !");
            Console.WriteLine("Il vous reste " + userMoney);
            Console.WriteLine("----------------------------------------------------------------------");
        }
        else
        {
            Console.WriteLine("Erreur lors de la transaction.");
        }

    }
}