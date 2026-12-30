using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Text;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .Build();

var connectionString = configuration.GetConnectionString("LmsTrainingLab")
    ?? throw new InvalidOperationException("Connection string 'LmsTrainingLab' not found.");

// // D01
// Console.WriteLine("\n=== D01 ===");

// using (var connection = new SqlConnection(connectionString))
// {
//     await connection.OpenAsync();

//     Console.WriteLine("Page | Course Code | Course Title | Credit Hours | Department");

//     var page1 = await SearchCoursesAsync(connection, "CS", "data", 3m, pageNumber: 1, pageSize: 10);
//     foreach (var row in page1)
//     {
//         Console.WriteLine($"1 | {row.Code} | {row.Title} | {row.CreditHours:0.##} | {row.DepartmentName}");
//     }

//     var page2 = await SearchCoursesAsync(connection, null, null, null, pageNumber: 2, pageSize: 10);
//     foreach (var row in page2)
//     {
//         Console.WriteLine($"2 | {row.Code} | {row.Title} | {row.CreditHours:0.##} | {row.DepartmentName}");
//     }
// }

// static async Task<IEnumerable<CourseRow>> SearchCoursesAsync(
//     SqlConnection connection,
//     string? departmentCode,
//     string? titleContains,
//     decimal? minCreditHours,
//     int pageNumber,
//     int pageSize = 10)
// {
//     var sql = new StringBuilder("""
//         SELECT
//             c.Code,
//             c.Title,
//             c.CreditHours,
//             d.Name AS DepartmentName
//         FROM academic.Courses c
//         INNER JOIN academic.Departments d ON d.Id = c.DepartmentId
//         WHERE 1 = 1
//         """);

//     var parameters = new DynamicParameters();

//     if (!string.IsNullOrWhiteSpace(departmentCode))
//     {
//         sql.AppendLine("  AND d.Code = @DepartmentCode");
//         parameters.Add("DepartmentCode", departmentCode.Trim());
//     }

//     if (!string.IsNullOrWhiteSpace(titleContains))
//     {
//         sql.AppendLine("  AND c.Title LIKE @TitlePattern");
//         parameters.Add("TitlePattern", $"%{titleContains.Trim()}%");
//     }

//     if (minCreditHours.HasValue)
//     {
//         sql.AppendLine("  AND c.CreditHours >= @MinCreditHours");
//         parameters.Add("MinCreditHours", minCreditHours.Value);
//     }

//     sql.AppendLine("""
//         ORDER BY c.Title ASC, c.Code ASC
//         OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
//         """);

//     parameters.Add("Offset", (pageNumber - 1) * pageSize);
//     parameters.Add("PageSize", pageSize);

//     return await connection.QueryAsync<CourseRow>(sql.ToString(), parameters);
// }


// D02
Console.WriteLine("\n=== D02 ===");
Console.WriteLine("Output");

using (var connection = new SqlConnection(connectionString))
{
    await connection.OpenAsync();

    var existingEmail = await connection.QueryFirstAsync<string>(
        "SELECT TOP (1) Email FROM [identity].Users WHERE IsDeleted = 0;");

    await PrintLoginResultAsync(connection, existingEmail);
    await PrintLoginResultAsync(connection, "ghost@simulation.academy");
}

static async Task PrintLoginResultAsync(SqlConnection connection, string email)
{
    const string sql = """
        SELECT
            Id,
            FirstName,
            Status
        FROM [identity].Users
        WHERE Email = @Email;
        """;

    // Why SingleOrDefault and not FirstOrDefault for an e-mail?
    // An e-mail address uniquely identifies a single user account.
    // SingleOrDefaultAsync verifies that at most one row matches (throwing if duplicate emails exist in the database),
    // whereas FirstOrDefaultAsync would silently ignore duplicate-account corruption and log into the first match.
    var user = await connection.QuerySingleOrDefaultAsync<LoginUser>(sql, new { Email = email });

    if (user is null)
    {
        Console.WriteLine("wrong e-mail or password");
    }
    else
    {
        Console.WriteLine($"welcome {user.FirstName}");
    }
}




public sealed record CourseRow(string Code, string Title, decimal CreditHours, string DepartmentName);
public sealed record LoginUser(long Id, string FirstName, byte Status);