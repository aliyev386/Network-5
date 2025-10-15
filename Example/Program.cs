using Microsoft.EntityFrameworkCore;
using Server.Models;
using System.Net;
using System.Net.Sockets;

namespace Server;

public class Program
{


    private static string GenerateVIN(Random random)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        char[] vin = new char[17];
        for (int i = 0; i < vin.Length; i++)
        {
            vin[i] = chars[random.Next(chars.Length)];
        }
        return new string(vin);
    }
    public static Car ParseCar(string carData)
    {
        var parts = carData.Split(',', StringSplitOptions.TrimEntries);
        return new Car
        {
            Id = int.Parse(parts[0]),
            Make = parts[1],
            Model = parts[2],
            Year = short.Parse(parts[3]),
            VIN = parts[4],
            Color = parts[5]
        };
    }


    static void Main(string[] args)
    {

        using var db = new Context.AppDbContext();

        //var cars = new List<Car>                                         // idleri yazmirig cunki default teyin edilecek
        //    {
        //        new Car { Make = "Toyota", Model = "Corolla", Year = 2019, VIN = "JTDBU4EE9B9123456", Color = "White" },
        //        new Car { Make = "BMW", Model = "X5", Year = 2022, VIN = "WBAVL1C59EVR67890", Color = "Black" },
        //        new Car { Make = "Mercedes-Benz", Model = "C200", Year = 2020, VIN = "WDDGF8AB4EA123321", Color = "Silver" },
        //        new Car { Make = "Ford", Model = "Focus", Year = 2018, VIN = "1FADP3F25JL456789", Color = "Blue" },
        //        new Car { Make = "Hyundai", Model = "Elantra", Year = 2021, VIN = "KMHD84LF1LU012345", Color = "Red" }
        //    };

        //foreach (var car in cars)
        //{
        //    db.Cars.Add(car);
        //}
        //db.SaveChanges();

        string[] carsOptions = { };

        foreach (var car in db.Cars)
        {

            Console.WriteLine($"{car.Id} - {car.Make} {car.Model} ({car.Color})");
            carsOptions = carsOptions.Append($"{car.Id} - {car.Make} {car.Model} ({car.Color})").ToArray();

        }


        var ip = IPAddress.Parse("127.0.0.1");
        var port = 27001;
        TcpListener tcpListener = new TcpListener(ip, port);
        tcpListener.Start(10);
        Console.WriteLine($"{tcpListener.Server.LocalEndPoint} listening.....");
        var client = tcpListener.AcceptTcpClient();
        Console.WriteLine($"{client.Client.RemoteEndPoint} connected server....");
        var stream = client.GetStream();
        var br = new BinaryReader(stream);
        var bw = new BinaryWriter(stream);

        string joined = string.Join('|', carsOptions);
        bw.Write(joined);

        int clientMsg2 = br.ReadInt32();
        Console.WriteLine($"{clientMsg2}");

        if (clientMsg2 == 0)                                               // Mellim siz yazdiginiz GetRandomCars ile yaziram dbdan goturmurdu o ona gore bele yazdim
        {
            var allCars = db.Cars.ToList();
            int count = Math.Min(10, allCars.Count);
            var randomCars = allCars
                .OrderBy(c => Guid.NewGuid()) 
                .Take(count)
                .ToList();
            string joinedCars = string.Join('|', randomCars.Select(c =>
                $"{c.Id}, {c.Make}, {c.Model}, {c.Year}, {c.VIN}, {c.Color}\n"));

            bw.Write(joinedCars);
        }


        if (clientMsg2 == 1)  //Append
        {
            string NewVin = GenerateVIN(new Random());
            bw.Write(NewVin);
            bw.Flush();

            string newCarData = br.ReadString();
            Car car = ParseCar(newCarData);

            car.Id = 0;
            db.Cars.Add(car);
            db.SaveChanges();

            bw.Write("Car added successfully....");
            bw.Flush();
            //  public int Id { get; set; }
            //  public string Make { get; set; }
            //  public string Model { get; set; }
            //  public short Year { get; set; }
            //  public string VIN { get; set; }
            //  public string Color { get; set; }

        }
        if (clientMsg2 == 2) // Update
        {
            int updateId = br.ReadInt32();
            var car = db.Cars.FirstOrDefault(c => c.Id == updateId);

            if (car == null)
            {
                bw.Write("Car not found!!!");
                bw.Flush();
            }
            else
            {
                string updatedData = br.ReadString();
                Car updatedCar = ParseCar(updatedData);

                car.Make = updatedCar.Make;
                car.Model = updatedCar.Model;
                car.Year = updatedCar.Year;
                car.Color = updatedCar.Color;

                db.SaveChanges();

                bw.Write("Car updated successfully...");
                bw.Flush();
            }
        }
        if (clientMsg2 == 3) // Delete
        {
            int deleteId = br.ReadInt32();
            var car = db.Cars.FirstOrDefault(c => c.Id == deleteId);

            if (car == null)
            {
                bw.Write("Car is not found!!!");
                bw.Flush();
            }
            else
            {
                db.Cars.Remove(car);
                db.SaveChanges();

                bw.Write("Car deleted successfully...");
                bw.Flush();
            }
        }





        client.Close();
        tcpListener.Stop();



    }


}