using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;

//class for creating a new pokemon creature

class Pokemon
{
    //Attributes of a pokemon
    // Variables that describe the class/oobj
    public int Id { get; set; }
    public string Name { get; set; }
    public string Type { get; set; }
    public int Level { get; set; }

} // end of pokemon class

//Class that runs the program
//When the program is executed, a new instance of the PokeonLINQLAB class 
//is created and the main method is called

class PokemonLinqLab
{
    //Main method- auto called when the program runs
    static void Main()
    {
        var Pokemons = new List<Pokemon>
        {
                new Pokemon{Id = 1, Name = "Bulbasaur", Type = "Grass", Level = 15},
                new Pokemon{Id=2, Name = "Charmander", Type ="Fire", Level = 36},
                new Pokemon{Id= 3 , Name = "Squirtle", Type ="Water", Level = 10 },
                new Pokemon{Id= 4, Name = "Pikachu", Type ="Electric", Level = 22},
                new Pokemon{Id= 5, Name = "Eeve", Type ="Normal", Level = 25 },
        };//end of list Pokemons 
        //LINQ querey to find pokemon that are ready to evolve with assumption that 16 is the first level of evolving
        var readyToEvolveQuery = from p in Pokemons
                                 where p.Level >= 16
                                 orderby p.Level ascending
                                 select p;
        //This is how the LInq query would look in SQL;
        // Selet * from pokemons where level >= 16 order by level

        //Execture the querry and display the results 
        Console.WriteLine("Pokemon Ready to Evolve: ");
        //use a foreach loop to iterate throuhhgh the lsit of elements 
        //Ones that were returned by the linq querey
        foreach (var pokemon in readyToEvolveQuery)
        {
            Console.WriteLine($"Name: {pokemon.Name}, Type: {pokemon.Type}, Level: {pokemon.Level}");
        }
    }//end method
}//end class