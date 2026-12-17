using System;
using System.Collections.Generic;
using System.IO;

public class CreationEmplacement //creation class emplacement 
{

    //=====================
    //STRUCTURE EMPLACEMENT
    //=====================
        public struct Emplacement // on def strcutur emplacement 
    {
        public string referenceprod; //ex:"PL001A
        public string code; //ex "A1"
        public int stock; 

    
        
    }

//==================
//STRUCTURE PRODUIT
//=================
    public struct Produit
{
    public float prix;// en euros
    public string reference;// PM6000
    public string nom; //sandwich 
}

   

//=========================
//CREATION DES EMPLACEMENTS
//=========================
    public Dictionary<Emplacement,Produit> creer_Emplacement()
    {
        string reponse; 
         Emplacement emplacement = new Emplacement //clé
        {
            referenceprod="",
            code="",
            stock=0,
        };

        Produit produit = new Produit //valeur
        {
            prix=0f,
            reference="",
            nom="",
        };
            // la clé du dictionnaire c'est l'emplacement et la valeur c'est le produit 
        
        Dictionary<Emplacement,Produit> mesEmplacements = new Dictionary<Emplacement,Produit>(); // créer lst Emplacment pour 

        acceuilEmplacement();
     while (true)
        {
           Console.Write("Veuillez saisir le code de l'emplacment exmeple: 'A1'"); // Demande le code 
        emplacement.code = Console.ReadLine();
        
        Console.WriteLine("Veuillez saisir la reference du produit exemple: 'PL001A'"); //Demande la ref 
        emplacement.referenceprod = Console.ReadLine();

        Console.WriteLine("Veuillez saisir le stock de l'emplacement exemple: '10'"); // Dmd le stock 
        emplacement.stock = int.Parse(Console.ReadLine()); 

        Console.WriteLine("saisir le nom du produit");
        produit.nom = Console.ReadLine();

        Console.WriteLine("Saisir la reference");
        produit.reference = Console.ReadLine();

        Console.WriteLine("Saisir le prix");
        produit.prix = float.Parse(Console.ReadLine());

        mesEmplacements.Add(emplacement, produit);

            Console.WriteLine("Votre premier emplacement est fait voulez-vous en faire un autre ? (taper oui ou non) ");
            reponse=Console.ReadLine();
            if(reponse == "non")
            {
                break;
            }
        }
        foreach (var paire in mesEmplacements)
            {
                Console.WriteLine(
                    "Code emplacement : " + paire.Key.code +
                    " | Référence emplacement : " + paire.Key.referenceprod +
                    " | Stock : " + paire.Key.stock +
                    " | Nom : " + paire.Value.nom +
                    " | Référence produit : " + paire.Value.reference +
                    " | Prix : " + paire.Value.prix + " €");
            }        

       
        return mesEmplacements;
    }
   
//=============
//FONCTION TEXT
//=============
  static void acceuilEmplacement()
    {
        Console.WriteLine("================================");
        Console.WriteLine("=   GESTION DES EMPLACEMENTS   =");
        Console.WriteLine("================================");
    }


}

