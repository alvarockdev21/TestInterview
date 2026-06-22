using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using WebApplication1.Abstraction;
using WebApplication1.Models;

namespace WebApplication1.Repository;

public class BicycleRepository(ILogger<BicycleRepository> logger) : IBicycleRepository
{
    ILogger<BicycleRepository> _logger = logger;

    public async Task<IEnumerable<Bicycle>> GetBicyclesAsync()
    {
        try
        {
            using (var connection = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=BicycleStore;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Application Name=\"SQL Server Management Studio\";Command Timeout=0"))
            {
                return await connection.QueryAsync<Bicycle>(
                    "dbo.usp_GetBicycles",
                    commandType: CommandType.StoredProcedure
                );
            }
        }
        catch (Exception ex)
        { 
            _logger.LogError($"{ex.Message}");
            return new List<Bicycle>();
        }
        
    }


    public async Task<bool> AddBicycleAsync(Bicycle bycicle)
    {
        bool result = false;
        try
        {
            using var connection = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=BicycleStore;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Application Name=\"SQL Server Management Studio\";Command Timeout=0");

            var parameters = new DynamicParameters();
            parameters.Add("@Id", bycicle.Id);
            parameters.Add("@Name", bycicle.Name);      
            parameters.Add("@Price", bycicle.Price);
            parameters.Add("@Brand", bycicle.Brand);

            // Assumes the stored procedure returns the new Id (SELECT CAST(SCOPE_IDENTITY() AS INT))
            var newId = await connection.ExecuteAsync(
                "dbo.usp_InsertBicycle",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            result = true;
        }
        catch (Exception ex)
        { 
           _logger.LogError($"{ex.Message}");
        }

        return result;
    }


    public async Task<bool> UpdateBicycleAsync(Bicycle bycicle)
    {
        bool result = false;
        try
        {
            using var connection = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=BicycleStore;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Application Name=\"SQL Server Management Studio\";Command Timeout=0");

            var parameters = new DynamicParameters();
            parameters.Add("@Id", bycicle.Id);
            parameters.Add("@Name", bycicle.Name);
            parameters.Add("@Price", bycicle.Price);
            parameters.Add("@Brand", bycicle.Brand);

            var newId = await connection.ExecuteAsync(
                "dbo.usp_UpdateBicycle",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            result = true;
        }
        catch (Exception ex)
        {
            _logger.LogError($"{ex.Message}");
        }

        return result;
    }


    public async Task<bool> DeleteBicycleAsync(int id)
    {
        bool result = false;
        try
        {
            using var connection = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=BicycleStore;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Application Name=\"SQL Server Management Studio\";Command Timeout=0");

            var parameters = new DynamicParameters();
            parameters.Add("@Id", id);
            
            var newId = await connection.ExecuteAsync(
                "dbo.usp_DeleteBicycle",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            result = true;
        }
        catch (Exception ex)
        {
            _logger.LogError($"{ex.Message}");
        }

        return result;
    }
}
