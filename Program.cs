using Microsoft.Data.SqlClient;

class Program
{
    static void Main()
    {
        var db = new Database();

        while (true)
        {
            Console.WriteLine("\n===== Додаток 'Музична школа' =====");
            Console.WriteLine("1 — Показати студентів");
            Console.WriteLine("2 — Додати студента");
            Console.WriteLine("3 — Оновити email студента");
            Console.WriteLine("4 — Видалити студента");
            Console.WriteLine("5 — JOIN-запит");
            Console.WriteLine("6 — Фільтрація");
            Console.WriteLine("7 — Агрегатний запит");
            Console.WriteLine("0 — Вихід");
            Console.Write("> ");

            string? choice = Console.ReadLine();
            if (choice == null) continue;

            switch (choice)
            {
                case "1": ShowStudents(db); break;
                case "2": AddStudent(db); break;
                case "3": UpdateStudentEmail(db); break;
                case "4": DeleteStudent(db); break;
                case "5": JoinQuery(db); break;
                case "6": FilterQuery(db); break;
                case "7": AggregateQuery(db); break;
                case "0": return;
            }
        }
    }

    // === 1. Відображення студентів ===
    static void ShowStudents(Database db)
    {
        Console.WriteLine("\n=== Список студентів ===");
        using var conn = db.GetConnection();
        conn.Open();

        string sql = "SELECT ID, FirstName, LastName FROM Students";
        using var cmd = new SqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            Console.WriteLine($"{reader.GetInt32(0)} — {reader.GetString(1)} {reader.GetString(2)}");
        }
    }


    // === 2. Додавання студента ===
    static void AddStudent(Database db)
    {
        Console.Write("Ім’я: ");
        string? first = Console.ReadLine() ?? "";

        Console.Write("Прізвище: ");
        string? last = Console.ReadLine() ?? "";

        Console.Write("Email: ");
        string? email = Console.ReadLine() ?? "";

        using var conn = db.GetConnection();
        conn.Open();

        string sql = "INSERT INTO Students (FirstName, LastName, Email) VALUES (@fn, @ln, @em)";
        using var cmd = new SqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@fn", first);
        cmd.Parameters.AddWithValue("@ln", last);
        cmd.Parameters.AddWithValue("@em", email);

        cmd.ExecuteNonQuery();
        Console.WriteLine("\nСтудента додано!");
    }


    // === 3. Оновлення email ===
    static void UpdateStudentEmail(Database db)
    {
        Console.Write("Введіть ID студента: ");
        string? input = Console.ReadLine();
        if (!int.TryParse(input, out int id))
        {
            Console.WriteLine("Помилка: некоректний ID.");
            return;
        }

        Console.Write("Новий email: ");
        string? email = Console.ReadLine() ?? "";

        using var conn = db.GetConnection();
        conn.Open();

        string sql = "UPDATE Students SET Email=@em WHERE ID=@id";
        using var cmd = new SqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@em", email);

        cmd.ExecuteNonQuery();
        Console.WriteLine("Email оновлено!");
    }


    // === 4. Видалення студента ===
    static void DeleteStudent(Database db)
    {
        Console.Write("Введіть ID студента для видалення: ");
        string? input = Console.ReadLine();
        if (!int.TryParse(input, out int id))
        {
            Console.WriteLine("Помилка: некоректний ID.");
            return;
        }

        using var conn = db.GetConnection();
        conn.Open();

        string sql = "DELETE FROM Students WHERE ID=@id";
        using var cmd = new SqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();

        Console.WriteLine("Студента видалено!");
    }


    // === 5. JOIN-запит ===
    static void JoinQuery(Database db)
    {
        using var conn = db.GetConnection();
        conn.Open();

        string sql = @"
            SELECT s.FirstName, s.LastName, c.Name
            FROM Enrollments e
            JOIN Students s ON e.StudentID = s.ID
            JOIN Courses c ON e.CourseID = c.ID";

        using var cmd = new SqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();

        Console.WriteLine("\n=== JOIN-результат ===");

        while (reader.Read())
        {
            Console.WriteLine($"{reader.GetString(0)} {reader.GetString(1)} — {reader.GetString(2)}");
        }
    }


    // === 6. Фільтрація ===
    static void FilterQuery(Database db)
    {
        Console.Write("Показати студентів, народжених після року: ");
        string? input = Console.ReadLine();
        if (!int.TryParse(input, out int year))
        {
            Console.WriteLine("Помилка: введіть число.");
            return;
        }

        using var conn = db.GetConnection();
        conn.Open();

        string sql = "SELECT FirstName, LastName, DOB FROM Students WHERE YEAR(DOB) > @y";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@y", year);

        using var reader = cmd.ExecuteReader();

        Console.WriteLine("\n=== Результат фільтрації ===");
        while (reader.Read())
        {
            Console.WriteLine($"{reader.GetString(0)} {reader.GetString(1)} — {reader.GetDateTime(2)}");
        }
    }


    // === 7. Агрегатний запит ===
    static void AggregateQuery(Database db)
    {
        using var conn = db.GetConnection();
        conn.Open();

        string sql = "SELECT COUNT(*) FROM Students";
        using var cmd = new SqlCommand(sql, conn);

        int count = (int)cmd.ExecuteScalar();
        Console.WriteLine($"\nЗагальна кількість студентів: {count}");
    }
}