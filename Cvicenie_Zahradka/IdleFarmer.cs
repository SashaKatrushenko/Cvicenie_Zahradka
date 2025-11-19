using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Cvicenie_Zahradka
{
    public class IdleFarmer
    {
        public int PriceOfPlant { get; set; }
        public int Money { get; set; } = 15;
        public Random RandomGenerator {  get; set; } = new Random();
        public int Day {  get; set; }
        public List<Plant> Field {  get; set; } = new List<Plant>();
        public List<Plant> Storage { get; set; } = new List<Plant>();


        public void StartGame()
        {

            Plant cibula = new Plant("cibula", 5, 3);
            Plant baobab = new Plant("Baobab", 15, 17);
            Plant zemiak = new Plant("Zemiacik", 10, 10);

            Field.Add(cibula);
            Field.Add(baobab);
            Field.Add(zemiak);
        

            while (true)
            {
                Day++;
                foreach (Plant plant in Field)
                {
                    plant.TimeInGround++;
                }

                foreach (Plant plant in Field)
                {
                    Console.WriteLine(plant);
                }

                List<Plant> harvestedPlants = new List<Plant>();
                foreach (Plant plant in Field)
                {
                    if (plant.TimeInGround >= plant.TimeForHarvest)
                    {
                        Console.WriteLine("Rastlina vyrastla " + plant);
                        harvestedPlants.Add(plant);
                    }
                }

                foreach (Plant plant in harvestedPlants)
                {
                    Field.Remove(plant);
                    Storage.Add(plant);
                }

                Console.WriteLine("Koniec dna " + Day);

                Console.WriteLine("Peniazenka: " + Money);
                Console.WriteLine("Menu:");
                Console.WriteLine("Enter novy den");
                Console.WriteLine("1. Kupit rastlinku (6e)");
                Console.WriteLine("2. Otvorit sklad");
                Console.WriteLine("3. Predat vsetku zeleninu");

               

                string input = Console.ReadLine();
                switch(input)
                {
                    case "1":
                        int PriceOfPlant = 6;
                        if (PriceOfPlant < 6)
                        {
                            Console.WriteLine("Nemas peniaze!");
                            if (Money < 0) Money = 0;
                            Console.ReadLine();
                            break;
                        }
                       
                        Money -= PriceOfPlant;
                        Plant newPlant = new Plant("Zelenina", RandomGenerator.Next(10, 30), RandomGenerator.Next(5, 15));
                        Field.Add(newPlant);
         
                        break;
                    case "2":
                        foreach (Plant plant in Storage)
                        {
                            Console.WriteLine(plant);
                        }
                        Console.ReadLine();
                        break;
                        case"3":
                        int sum = 0;
                        foreach(Plant plant in Storage)
                        {
                             sum += plant.Price; 
                        }
                        Money += sum * Storage.Count;
                        Storage.Clear();
                        break;
                        default:
                        break;
                }

                Console.Clear();
            }


        }
    }

}
