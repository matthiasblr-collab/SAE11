using System;
using System.Collections.Generic;
using System.IO;
class test
{
    static Emplacment ()
    {
        creer_Emplacement();
    }
    





    //=====================
    //STRUCTURE EMPLACEMENT
    //=====================
        public struct Emplacment // on def strcutur emplacement 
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
    static Emplacement creer_Emplacement()
    {
        Emplacement emplacement = new Emplacement 
        {
            referenceprod="",
            code="",
            stock=""
        };

        Produit produit = new Produit
        {
            prix="",
            reference="",
            nom="",
        };

        Dictionary<Emplacement,Produit> monEmplacement = new Dictionary<Emplacement,Produit>(); // créer lst Emplacment pour 

        accueilEmplacement();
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
        }


       return monEmplacement;
    }
    //========================
    //GESTION DES EMPLACEMENTS
    //========================
   


//=============
//FONCTION TEXT
//============= 
  public void acceuilEmplacement()
    {
        Console.WriteLine("================================");
        Console.WriteLine("=   GESTION DES EMPLACEMENTS   =");
        Console.WriteLine("================================");
    }


}


