
using System;
using System.Collections.Generic;
using System.IO;

 class CreationEmplacement //creation class emplacement 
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
    static void Main()
    {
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

        break;
        }
        foreach(Emplacement key in mesEmplacements.Keys)
        {
         Console.WriteLine(key + " " +mesEmplacements[key] );   
        }
        
        



       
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

