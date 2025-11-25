using EF3Assm.DatabaseContext;
using EF3Assm.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace EF3Assm
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //using CompanyDbContext db = new CompanyDbContext();

            ////1.Insert Airline
            //var airline = new Airline
            //{
            //    AirlineName = "EgyptAir",
            //    ContactPerson = "Ahmed Ali",
            //    Phones = "0123456789, 0113654789",
            //    AirlineAddress = "Cairo"

            //};
            //db.Add(airline);
            //db.SaveChanges();
            ////=====================================================
            ////2.Add AirCraft

            //var airlines = db.Set<Airline>().FirstOrDefault(a => a.AirlineName == "EgyptAir");
            //var aircraft = new AirCraft
            //{
            //    Model = "Model01",
            //    Capacity = 180,
            //    AirlineId = airline.AirlineId   // ← شوف هنا!


            //};
            //db.AirCraft.Add(aircraft);
            //db.SaveChanges();
            ////=======================================================
            ////3.Insert Transaction

            //var t = new Transactions
            //{
            //    Description = "Tickets",
            //    Amount = 50000,
            //    Date = DateTime.Now,
            //    AirlineId = airline.AirlineId
            //};
            //db.Transactions.Add(t);
            //db.SaveChanges();
            ////=========================================================
            ////4. Select all employees working in EgyptAir'
            //var employees = db.Employee.
            //    Where(w => w.EmpAirline.AirlineName == "EgyptAir");

            //foreach (var emp in employees)
            //{
            //    Console.WriteLine(emp.Name);
            //}

            ////=========================================================
            ////5. Show all transactions for EgyptAir
            //var lis = db.Transactions
            //    .Where(t => t.TAirline.AirlineName == "EgyptAir")
            //    .Select(t => new
            //    {
            //        t.TransactionId,
            //        t.Description,
            //        t.Amount

            //    });

            //foreach (var item in lis)
            //    Console.WriteLine($"{item.TransactionId} - {item.Description} - {item.Amount}");

            ////=========================================================
            ////6. Total number of employees for each airline

            //var groups = db.Employee
            //    .GroupBy(e => e.EmpAirline.AirlineName)
            //    .Select(g => new
            //    {
            //        Airline = g.Key,
            //        Count = g.Count()
            //    });
            //foreach (var item in groups)
            //    Console.WriteLine($"{item.Airline}: {item.Count} Employees");
        



            ////=========================================================
            ////7.Update AirCraft Capacity

            //var a=db.AirCraft.FirstOrDefault(e=>e.Model== "Model01");
            //a.Capacity = 200;
            //db.SaveChanges();

            ////=========================================================
            ////8.Delete transactions older than 2020

            //var oldtr = db.Transactions
            //    .Where(t => t.Date.Year < 2020);
            //db.Transactions.RemoveRange(oldtr);
            //db.SaveChanges();


            ////=========================================================
            ////9. Insert Route (Cairo → Dubai)

            //var route = new Route
            //{
            //    Origin = "Cairo",
            //    Destination = "Dubai",
            //    Classification = "International",
            //    Distance = 2400

            //};

            //db.Route.Add(route);
            //db.SaveChanges();


            ////============================================================
            ////10. Assign Aircraft Model01 to Route with Duration and Price

            //var ac= db.AirCraft.FirstOrDefault(a=>a.Model== "Model01");
            //var ac2= db.Route
            //    .FirstOrDefault(r => r.Origin == "Cairo" && r.Destination == "Dubai");

            //var assign = new AirCraftRoute
            //{
            //    AirCraftId = ac.AirCraftId,
            //    RouteId = route.RouteId,
            //    Duration = TimeSpan.FromHours(4),
            //    Price = 3000,
            //};

            //db.AirCraftRoute.Add(assign);
            //db.SaveChanges();
        }
    }
}
