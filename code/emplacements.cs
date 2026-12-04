using System;
using System.Collections.Generic;
using System.IO;

public class CreationEmplacement //creation class emplacement 
{
        public struct Emplacment // on def strcutur emplacement 
    {
        public string referenceprod; //ex:"PL001A
        public string code; //ex "A1"
        public int stock; 

    
        
    }

    //==========================================
    //LANCEMENT DE LA CREATION DES EMPLACEMENTS
    //==========================================
    public void DefinirEmplacement()
    {
        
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
        List<Emplacement> monEmplacement = new List<Emplacement>();

        accueilEmplacement();
     while (true)
        {
           Console.Write("Veuillez saisir le code de l'emplacment exmeple: 'A1'");
        emplacement.code = Console.ReadLine();

        Console.Write("Veuillez saisir la reference du produit exemple: 'PL001A'");
        emplacement.referenceprod = Console.ReadLine();

        Console.Write("Veuillez saisir le stock de l'emplacement exemple: '10'");
        emplacement.stock = int.Parse(Console.ReadLine()); 
        }
       return emplacement;
    }
    
    static void gestion_Emplacement(List<Emplacement> monEmplacement)
    {
    
    }



  public void acceuilEmplacement()
    {
        Console.WriteLine("================================");
        Console.WriteLine("=  GESTION DES EMPLACEMENTS  =");
        Console.WriteLine("================================");
    }


}

