using System;
using Npgsql;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography.X509Certificates;

namespace CaseStudy
{
    internal class CaseStudy
    {

        //Connection to PostgreSQL
        private static string Host = "localhost";
        private static string User = "postgres";
        private static string DBname = "postgres";
        private static string Password = "admin";
        private static string Port = "5432";

        public static string connString =
                String.Format(
                    "Host={0};Username={1};Database={2};Port={3};Password={4};SSLMode=Prefer",
                    Host,
                    User,
                    DBname,
                    Port,
                    Password);
        static void Main(string[] args)
        {
            //CreateProject("Testtest");
            //GetProjects();

            int valg = 0;

            // Opprette nytt prosjekt


            // Opprette arbeidsorde med fleire ordrelinjer
            //      Opprette ny arbeidsordre 
            //      Opprette individuelle ordrelinjer
            // Hente arbeidsordre med totalvekt.
            do
            {
                valg = Menu();

                switch (valg)
                {
                    case 1:             //New project
                        NewProject();
                        break;
                    case 2:             //New work order
                        NewWorkOrder();
                        break;
                    case 3:             //Get work order with weight
                        GetWorkOrderWithWeight();
                        break;
                }

            } while (valg != 4);


        }


        public static int Menu()
        {
            while (true)
            {
                Console.WriteLine("\nVelg et alternativ:");
                Console.WriteLine("1 - Lag ett nytt prosjekt");
                Console.WriteLine("2 - Opprette ny arbeidsordre");
                Console.WriteLine("3 - Hente arbeidsordre med totalvekt");
                Console.WriteLine("4 - Avslutt program");
                Console.Write("Ditt valg: ");

                var input = Console.ReadLine();

                if (int.TryParse(input, out int choice) && choice is >= 1 and <= 4)
                    return choice;

                Console.WriteLine("Ugyldig valg, prøv igjen.");
            }
        }

        // Get a list of existing projects
        public static void GetProjects()
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                using (var command = new NpgsqlCommand("SELECT * FROM project", conn))
                {
                    Console.WriteLine("Prosjekt: ");
                    Console.WriteLine("ID |     Navn");
                    var reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        Console.Write(reader.GetInt32(0).ToString());
                        Console.Write(" | ");
                        Console.WriteLine(reader.GetString(1));
                    }
                }
            }

        }

        // Create a new project with project name as argument
        public static void CreateProject(string projectName)
        {


            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                using (var command = new NpgsqlCommand("INSERT INTO project (project_name) VALUES (@n)", conn)) {
                    command.Parameters.AddWithValue("n", projectName);
                    command.ExecuteNonQuery();

                }
            }
        }

        // 
        public static void NewProject()
        {
            Console.Write("Skriv inn prosjektnavn:  ");
            string projectName = Console.ReadLine();

            if (string.IsNullOrEmpty(projectName))
            {
                Console.WriteLine("Ugyldig navn.");
                return;
            }

            CreateProject(projectName);

        }

        public static void NewWorkOrder()
        {
            // List all projects
            GetProjects();


            // Let user choose project from list
            int projectID = ChooseProject();

            // Create new Work order
            int workOrderID = CreateNewWorkOrder(projectID);

            do
            {
                // Choose items and quantity to go into new orderline.
                // List items
                ShowProducts();

                ChooseProducts(workOrderID);


            }while(AddMoreProducts());
        }

        public static int ChooseProject(){
            int input = 0;

            Console.WriteLine("Velg prosjekt ID");
            input = int.Parse(Console.ReadLine());
            
            return input;
        }

        public static void GetWorkorders(int projectID)
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                using (var command = new NpgsqlCommand("SELECT work_order_id FROM workorder WHERE projectid = @i", conn))
                {
                    command.Parameters.AddWithValue("i", projectID);
                    var reader = command.ExecuteReader();
                    Console.WriteLine("Test");
                    Console.WriteLine("Arbeidsordre tilgjengelige i prosjekt nummer: " + projectID);
                    while (reader.Read())
                    {
                        Console.WriteLine(reader.GetInt32(0).ToString());
                    }
                }
            }
        }

        public static int ChooseWorkOrder()
        {
            int input =0;

            Console.WriteLine("Velg arbeidsordre");
            input = int.Parse(Console.ReadLine());

            return input;
        }

        public static int CreateNewWorkOrder(int projectID)
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                using (var cmd = new NpgsqlCommand(
                    @"INSERT INTO workorder (projectid)
                    VALUES (@pId)
                    RETURNING work_order_id", conn
                    ))
                {
                    cmd.Parameters.AddWithValue("pId", projectID);

                    int newId = (int)cmd.ExecuteScalar();

                    return newId;
                }

            }
        }
        public static void ShowProducts()
        {
            using (var conn = new NpgsqlConnection(connString)) { 
                conn.Open();

                using (var command = new NpgsqlCommand("SELECT * FROM product", conn))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        Console.WriteLine("\n --- Produktliste ---");
                        while (reader.Read())
                        {
                            Console.Write("ID: ");
                            Console.Write(reader.GetInt32(0).ToString());
                            Console.Write("  |  Produknavn: ");
                            Console.Write(reader.GetString(1));
                            Console.Write("  |  Vekt(KG): ");
                            Console.WriteLine(reader.GetInt32(2).ToString());
                        }

                    }
                }
            
            }
        }

        public static void ChooseProducts(int workOrderID)
        {
            Console.Write("Velg produkt ID: ");
            int productId = int.Parse(Console.ReadLine());

            Console.Write("Antall: ");
            int quantity = int.Parse(Console.ReadLine());
            InsertOrderLine(workOrderID, productId, quantity);

        }

        public static void InsertOrderLine(int workOrderId, int productID, int quantity)
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                using (var cmd = new NpgsqlCommand(@"INSERT INTO orderline (workOrderId, productId, quantity) 
                VALUES (@woId, @pId, @qty)", conn))
                {
                    cmd.Parameters.AddWithValue("woId", workOrderId);
                    cmd.Parameters.AddWithValue("pId", productID);
                    cmd.Parameters.AddWithValue("qty", quantity);
                    
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static bool AddMoreProducts()
        {
            Console.Write("Legg til flere produkt? j/n: ");
            string input = Console.ReadLine();

            if (input != "j") return false;
            else return true;
        }

        public static void GetWorkOrderWithWeight()
        {
            // Get list over all projects
            GetProjects();
            // Choose a project
            int projectId = ChooseProject();
            // Get a list over all work orders
            GetWorkorders(projectId);
            // Choose work order
            int workOrderId = ChooseWorkOrder();
            // Get all order lines, show them and add total weight
            DisplayWorkOrder(workOrderId);

        }

        public static void DisplayWorkOrder(int workOrderId)
        {
            double quantity = 0;
            double weight = 0.0;
            double totalWeight = 0.0;
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                using (var cmd = new NpgsqlCommand(@"
                    SELECT
                        ol.order_line_id, 
                        p.product_name,
                        ol.quantity, 
                        p.weight 
                    FROM orderline ol
                    JOIN product p on p.product_id = ol.productid
                    WHERE ol.workorderid = @woId", conn))
                {
                    cmd.Parameters.AddWithValue("woId", workOrderId);
                    
                    using (var reader = cmd.ExecuteReader())
                    {
                        Console.WriteLine("\n --- Ordrelinjer ---");
                        while (reader.Read())
                        {
                            Console.Write("\n");
                            Console.Write("ID: ");
                            Console.Write(reader.GetInt32(0).ToString());
                            Console.Write("  |  Produknavn: ");
                            Console.Write(reader.GetString(1));
                            quantity = reader.GetInt32(2);
                            Console.Write($"  |  Kvantitet: {quantity}");
                            weight = (double)reader.GetDecimal(3);
                            Console.Write($"  |  Vekt(KG): {weight}");
                            totalWeight = totalWeight + (quantity * weight);
                        }

                        Console.WriteLine($"\nSamla vekt(KG): {totalWeight}");

                    }
                }
            }
        }

    }
}
