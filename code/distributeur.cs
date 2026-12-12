using System;
using System.Collections.Generic;
using System.IO;
public class CreationDistributeur
{
  public struct Distributeur // on définit une structure Distributeur qui contient les informations d'un distributeur
  {
    public string id;
    public string nomOrganisation;
    public string loc;



  }
  public void LancerGestion()// lance la gestion des distributeur 
  {
    List<Distributeur> monDistri = new List<Distributeur>();// on crée une liste de distributeurs pour stocker les distributeurs créés par l'utilisateur

    acceuil();
    Console.Write("Veuillez saisir votre nom d'utilisateur:");
    string user = Console.ReadLine();
    Console.WriteLine("Enchanté " + user);

    Console.WriteLine("Voulez-vous accéder au mode d'emploie ?");
    Console.WriteLine("Saisir 'oui' ou 'non'.");
    if( user == "oui") // si user saisi oui utilisé le MD emploie 
    {
      if(File.Exists("modedemploie.txt"))
      {
        FileStream fs = new FileStream("modedemploie.txt",FileMode.Open, FileAccess.Read);
        StreamReader mdemploie = new StreamReader(fs);
      }
    }
    else if(user == "non") // si il saisi non ne rine afficher 
    {
      return;
    }

   gestion_Distributeur(monDistri, user);

    Fin();
    
   
  }

 





//=========================
//CREATION DES DISTRIBUTEUR
//=========================

  static Distributeur creer_Distributeur()
  {
    Distributeur distributeur = new Distributeur
    {
      id = "",
      loc = "",
      nomOrganisation = ""
    };
    while(distributeur.id == null || distributeur.id.Length != 5) // tant que l'ID est null ou que sa longueur n'est pas égale à 5, on continue à demander à l'utilisateur de saisir un ID valide
    {
      Console.WriteLine("Veuillez créer un nouveau distributeur. Commencer par remplir son ID: "); 
          distributeur.id = Console.ReadLine();
          if (distributeur.id !=null && distributeur.id.Length == 5) // si l'ID est valide, on demande à l'utilisateur de saisir la localisation et le nom de l'organisation
      {
        Console.WriteLine("veuillez saisir sa localisation: ");
          distributeur.loc = Console.ReadLine();
          Console.WriteLine("veuillez saisir le nom de l'organisation: ");
         distributeur.nomOrganisation = Console.ReadLine();
      }
        else if(distributeur.id == null || distributeur.id. Length !=5)
      {
        Erreur(); // si l'ID n'est pas valide, on affiche un message d'erreur et on continue à demander à l'utilisateur de saisir un ID valide
      }
    } 
    return distributeur;
  }

//========================
//GESTION DES DISTRIBUTEUR
//========================

  static void gestion_Distributeur(List<Distributeur>  monDistri, string user) //liste de distributeur 
  {
    
      Distributeur nvDistri=creer_Distributeur();// on appelle la fonction creer_Distributeur() pour créer un nouveau distributeur
    monDistri.Add(nvDistri);// on ajoute le nouveau distributeur à la première case vide du tableau
      creation();
      
       while(true)// on parcourt la liste 
    {
       Console.WriteLine("Voulez-vous créer un autre distributeur? (tapez 'oui' pour en créer un autre ou 'non' pour arrêter)");
       user = Console.ReadLine();
      if(user == "oui")// si l'utilisateur veut créer un autre distributeur, on appelle la fonction creer_Distributeur() pour créer un nouveau distributeur
        {
           nvDistri=creer_Distributeur();
           monDistri.Add(nvDistri);
        }
     else if(user == "non")// si l'utilisateur veut arrêter, on sort de la boucle
        {
          break;
        }
      break;
    }

    foreach(Distributeur distrb in monDistri)
    {
      Console.WriteLine("L'Identifient du distributeur est : " + distrb.Key.id + 
                        "La localisation du distributeur est : " + distrb.Key.loc + 
                        "L'organisation : " + distrb.Key.nomOrganisation);
    }
  
  }

  //=================
  //FONCTION DE TEXTE
  //=================

  static void creation()
  {
    Console.WriteLine("================================================");
    Console.WriteLine("   Super votre distributeur vient d'être créé   ");
    Console.WriteLine("================================================");
  }

  static void Erreur()
  {
   Console.WriteLine("======================================================");
   Console.WriteLine("   Il y'a une ERREUR votre ID doit avec 5 caractères  ");
   Console.WriteLine("======================================================");
  }


  static void Fin()
  {
    Console.WriteLine("==========");
    Console.WriteLine("AU REVOIR ");
    Console.WriteLine("==========");
  } 

   static void acceuil()
  {
    Console.WriteLine("=================================");
    Console.WriteLine("   SALUT BIENVENU DANS LE MENU   ");
    Console.WriteLine("=================================");
  }
}











