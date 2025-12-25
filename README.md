# RestAPI Practice

This is a .NET 8 Web API project using Entity Framework Core and SQL Server, designed for Visual Studio.

## Project Structure
- **RestAPI/**: The main project folder.
  - **Controllers/**: API Controllers (`EmployeeController`, `WeatherForecastController`).
  - **Models/**: Data models (`Employee.cs`).
  - **Data/**: Database Context (`ApplicationDbContext.cs`).

## Prerequisites
- **Visual Studio 2022** (or later) with "ASP.NET and web development" workload.
- **SQL Server Express** or **LocalDB** (installed with Visual Studio).
- **.NET 8 SDK**.

## How to Run (Visual Studio)

1.  **Clone the repository**:
    ```bash
    git clone https://github.com/abhilasha-blossom/RestAPI.git
    cd RestAPI
    ```

2.  **Open the Solution**:
    - Open the `RestAPI.csproj` (or `.sln` if present) in Visual Studio.

3.  **Configure Database**:
    - Open `appsettings.json`.
    - Check the `ConnectionStrings`. It defaults to LocalDB:
      ```json
      "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=Employee;Trusted_Connection=True;MultipleActiveResultSets=true"
      ```
    - If you are using SQL Express, change it to `Server=.\\SQLEXPRESS;...`.

4.  **Update Database**:
    - Go to **Tools** > **NuGet Package Manager** > **Package Manager Console**.
    - Run the command:
      ```powershell
      Update-Database
      ```
    - This will apply the migrations and create the `Employee` database.

5.  **Run**:
    - Press **F5** or click the Green "Play" button (RestAPI).
    - The browser should open to the Swagger UI (e.g., `https://localhost:7xxx/swagger`).

## API Endpoints
- **GET** `/api/Employee`: Get all employees.
- **POST** `/api/Employee`: Add a new employee.
- **PUT** `/api/Employee/{id}`: Update an employee.
- **DELETE** `/api/Employee/{id}`: Delete an employee.
