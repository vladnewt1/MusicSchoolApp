# 📘 MusicSchoolApp

Консольний застосунок на **C# + ADO.NET** для роботи з базою даних **MusicSchoolDB**, створеною у рамках лабораторної роботи №1.

---

##  Функціональність

Застосунок підключається до Microsoft SQL Server за допомогою `Microsoft.Data.SqlClient`  
і дозволяє працювати з таблицею **Students**, а також виконувати аналітичні SQL-запити.

###  CRUD-операції над таблицею `Students`
- **Create** — додавання нового студента  
- **Read** — перегляд списку студентів  
- **Update** — оновлення email студента  
- **Delete** — видалення студента за його ID  

###  SQL-запити (вимога лабораторної)
- **JOIN-запит** — виведення студентів разом із курсами  
- **Фільтрація** — пошук студентів за умовою (рік народження > введений)  
- **Агрегатна функція** — підрахунок загальної кількості студентів  

---

##  Стек технологій
- **C# / .NET 8**
- **ADO.NET**
- **Microsoft.Data.SqlClient**
- **SQL Server (LocalDB або MSSQLSERVER)**

---

##  Підключення до бази

У файлі `Database.cs` використовується рядок підключення:

```csharp
_connectionString = "Server=VLADNEWT;Database=MusicSchoolDB;Trusted_Connection=True;TrustServerCertificate=True;";