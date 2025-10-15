using System;
using System.Net.Sockets;

namespace Client
{
    class Program
    {
        public static void Options(ref int selectedIndex2)
        {

            string[] options2 = {"Get Random cars",
                                 "Create new car",
                                 "Update car",
                                 "Delete car"  };
            
            ConsoleKey key2;
            do
            {
                Console.Clear();
                for (int i = 0; i < options2.Length; i++)
                {
                    if (i == selectedIndex2)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("-> " + options2[i]);
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine("   " + options2[i]);
                    }
                }   
                key2 = Console.ReadKey(true).Key;
                if (key2 == ConsoleKey.UpArrow)
                {
                    selectedIndex2 = (selectedIndex2 == 0) ? options2.Length - 1 : selectedIndex2 - 1;
                }
                else if (key2 == ConsoleKey.DownArrow)
                {
                    selectedIndex2 = (selectedIndex2 + 1) % options2.Length;
                }
            } while (key2 != ConsoleKey.Enter);
            if (selectedIndex2 == 0)
            {
                


            }
            
        }

        static void Main(string[] args)
        {
            
            var client = new TcpClient("127.0.0.1", 27001);

            var stream = client.GetStream();

            var bw = new BinaryWriter(stream);
            var br = new BinaryReader(stream);
            
            string data = br.ReadString();
            string[] carsOptions = data.Split('|', StringSplitOptions.RemoveEmptyEntries);
            int selectedIndex2 = 0;
            
            Options(ref selectedIndex2);
            Console.WriteLine(selectedIndex2);
            if (selectedIndex2 == 0)
            {
                bw.Write(0);
                bw.Flush();

                string randomCars = br.ReadString();
                string[] carsList = randomCars.Split('|', StringSplitOptions.RemoveEmptyEntries);

                Console.Clear();
                Console.WriteLine("Random Cars: ");
                foreach (var car in carsList)
                {
                    Console.WriteLine(car);
                }
            }
            if (selectedIndex2 == 1)   // Append
            {
                bw.Write(1);
                bw.Flush();
                string NewVin = br.ReadString();
                Console.WriteLine("Generated VIN: " + NewVin);
                Console.Write("Enter Make: ");
                string NewMake = Console.ReadLine()!;
                Console.Write("Enter Model: ");
                string NewModel = Console.ReadLine()!;
                Console.Write("Enter Year: ");
                short NewYear = short.Parse(Console.ReadLine()!);
                Console.Write("Enter Color: ");
                string NewColor = Console.ReadLine()!;
                string newCar = $"{0}, {NewMake}, {NewModel}, {NewYear}, {NewVin}, {NewColor}";
                bw.Write(newCar);
                bw.Flush();
                string result = br.ReadString();
                Console.WriteLine(result);

                //  public int Id { get; set; }
                //  public string Make { get; set; }
                //  public string Model { get; set; }
                //  public short Year { get; set; }
                //  public string VIN { get; set; }
                //  public string Color { get; set; }

            }
            if (selectedIndex2 == 2) // Update
            {
                bw.Write(2);
                bw.Flush();

                Console.Write("Enter the ID of car to update: ");
                int updateId = int.Parse(Console.ReadLine()!);
                bw.Write(updateId);
                bw.Flush();

                Console.Write("Enter new Make: ");
                string make = Console.ReadLine()!;
                Console.Write("Enter new Model: ");
                string model = Console.ReadLine()!;
                Console.Write("Enter new Year: ");
                short year = short.Parse(Console.ReadLine()!);
                Console.Write("Enter new Color: ");
                string color = Console.ReadLine()!;
                Console.Write("Enter new VIN: ");
                string vin = Console.ReadLine()!;

                string updatedCar = $"{updateId}, {make}, {model}, {year}, {vin}, {color}";
                bw.Write(updatedCar);
                bw.Flush();

                string result = br.ReadString();
                Console.WriteLine(result);
            }
            if (selectedIndex2 == 3) // Delete
            {
                bw.Write(3);
                bw.Flush();

                Console.Write("Enter the ID of car to delete: ");
                int deleteId = int.Parse(Console.ReadLine()!);
                bw.Write(deleteId);
                bw.Flush();

                string result = br.ReadString();
                Console.WriteLine(result);
            }

        }
    }
}