using System;
using System.IO;
class Program
{
    static void Main()
    {
      //============
      //DECLARATION
      //============
      CreationDistributeur gestion = new CreationDistributeur();// définir la class 
      CreationEmplacement emplacement = new CreationEmplacement(); //definir la class
    //=======
    // DEBUT
    //=======

     gestion.LancerGestion();
     emplacement.creer_Emplacement();
     
    }  
}    