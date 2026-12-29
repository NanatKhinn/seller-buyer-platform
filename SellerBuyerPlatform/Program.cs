using System;
using Microsoft.Data.SqlClient;
using SellerBuyerPlatform;

class Program
{
    static SqlConnectionStringBuilder _sqlConnectionStringBuilder = new SqlConnectionStringBuilder()
    {
        DataSource = "localhost", // Server Name
        InitialCatalog = "BuyerSellerPlatform", // Database Name
        UserID = "sa", // User ID
        Password = "sasa@123", // Password
        TrustServerCertificate = true
    };

    static string connStr = _sqlConnectionStringBuilder.ConnectionString;

    static void Main()
    {
        string choice = "";

        while (choice != "5")
        {
            Console.WriteLine("\n1. View Catalog");
            Console.WriteLine("2. List Artwork");
            Console.WriteLine("3. Buy Artwork");
            Console.WriteLine("4. View Receipts");
            Console.WriteLine("5. Exit");
            Console.Write("Choice: ");
            choice = Console.ReadLine() ?? "";

            if (choice == "1")
            {
                ShowCatalog();
            }
            else if (choice == "2")
            {
                AddArtwork();
            }
            else if (choice == "3")
            {
                BuyArtwork();
            }
            else if (choice == "4")
            {
                ShowReceipts();
            }
            else if (choice == "5")
            {
                Console.WriteLine("Bye!");
            }
            else
            {
                Console.WriteLine("Invalid choice.");
            }
        }
    }

    static void ShowCatalog()
    {
        using SqlConnection conn = new SqlConnection(connStr);
        conn.Open();

        string sql = "SELECT Id, Title, ArtistName, Price, IsSold FROM Artworks ORDER BY Id;";
        using SqlCommand cmd = new SqlCommand(sql, conn);
        using SqlDataReader reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            int id = reader.GetInt32(0);
            string title = reader.GetString(1);
            string artist = reader.GetString(2);
            decimal price = reader.GetDecimal(3);
            bool sold = reader.GetBoolean(4);

            string status = sold ? "SOLD" : "AVAILABLE";
            Console.WriteLine(id + " | " + title + " | " + artist + " | $" + price + " | " + status);
        }
    }

    static void AddArtwork()
    {
        Console.Write("Artist: ");
        string artist = Console.ReadLine() ?? "";

        Console.Write("Title: ");
        string title = Console.ReadLine() ?? "";

        Console.Write("Price: ");
        decimal price = decimal.Parse(Console.ReadLine() ?? "0");

        using SqlConnection conn = new SqlConnection(connStr);
        conn.Open();

        string sql = "INSERT INTO Artworks (Title, ArtistName, Price, IsSold) VALUES (@Title, @Artist, @Price, 0);";
        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Title", title);
        cmd.Parameters.AddWithValue("@Artist", artist);
        cmd.Parameters.AddWithValue("@Price", price);
        cmd.ExecuteNonQuery();

        Console.WriteLine("Saved!");
    }

    static void BuyArtwork()
    {
        ShowCatalog();

        Console.Write("Artwork ID: ");
        int id = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Buyer name: ");
        string buyer = Console.ReadLine() ?? "";

        using SqlConnection conn = new SqlConnection(connStr);
        conn.Open();

        string selectSql = "SELECT Title, Price, IsSold FROM Artworks WHERE Id = @Id;";
        using SqlCommand selectCmd = new SqlCommand(selectSql, conn);
        selectCmd.Parameters.AddWithValue("@Id", id);

        string title = "";
        decimal price = 0;
        bool sold = true;
        bool found = false;

        using (SqlDataReader reader = selectCmd.ExecuteReader())
        {
            if (reader.Read())
            {
                found = true;
                title = reader.GetString(0);
                price = reader.GetDecimal(1);
                sold = reader.GetBoolean(2);
            }
        }

        if (!found)
        {
            Console.WriteLine("Not found.");
            return;
        }

        if (sold)
        {
            Console.WriteLine("Already sold.");
            return;
        }

        decimal fee = price * 0.10m;
        decimal payout = price - fee;

        string updateSql = "UPDATE Artworks SET IsSold = 1 WHERE Id = @Id;";
        using SqlCommand updateCmd = new SqlCommand(updateSql, conn);
        updateCmd.Parameters.AddWithValue("@Id", id);
        updateCmd.ExecuteNonQuery();

        string insertSql = @"
            INSERT INTO Receipts (ArtworkId, BuyerName, TotalPaid, PlatformFee, ArtistPayout, CreatedAt)
            VALUES (@ArtworkId, @BuyerName, @TotalPaid, @PlatformFee, @ArtistPayout, SYSUTCDATETIME());";
        using SqlCommand insertCmd = new SqlCommand(insertSql, conn);
        insertCmd.Parameters.AddWithValue("@ArtworkId", id);
        insertCmd.Parameters.AddWithValue("@BuyerName", buyer);
        insertCmd.Parameters.AddWithValue("@TotalPaid", price);
        insertCmd.Parameters.AddWithValue("@PlatformFee", fee);
        insertCmd.Parameters.AddWithValue("@ArtistPayout", payout);
        insertCmd.ExecuteNonQuery();

        Console.WriteLine("Bought! Fee: $" + fee + " | Artist: $" + payout);
    }

    static void ShowReceipts()
    {
        using SqlConnection conn = new SqlConnection(connStr);
        conn.Open();

        string sql = @"
            SELECT r.Id, a.Title, r.BuyerName, r.TotalPaid, r.PlatformFee, r.ArtistPayout
            FROM Receipts r
            JOIN Artworks a ON a.Id = r.ArtworkId
            ORDER BY r.Id DESC;";
        using SqlCommand cmd = new SqlCommand(sql, conn);
        using SqlDataReader reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            Console.WriteLine(
                "#" + reader.GetInt32(0) +
                " | " + reader.GetString(1) +
                " | Buyer: " + reader.GetString(2) +
                " | Paid: $" + reader.GetDecimal(3) +
                " | Fee: $" + reader.GetDecimal(4) +
                " | Artist: $" + reader.GetDecimal(5));
        }
    }
}