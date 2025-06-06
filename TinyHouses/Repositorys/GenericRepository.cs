using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using TinyHouses.Context;

namespace TinyHouses.Repositories;

public class GenericRepository<T> where T : class
{
    protected readonly DapperContext _context;
    protected readonly string _tableName;

    public GenericRepository(DapperContext context, string tableName)
    {
        _context = context;
        _tableName = tableName;
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync()
    {
        var properties = typeof(T).GetProperties()
            .Where(p =>
                p.Name != "UserName" &&
                (p.PropertyType.IsPrimitive ||
                 p.PropertyType == typeof(string) ||
                 p.PropertyType == typeof(DateTime) ||
                 p.PropertyType == typeof(decimal) ||
                 p.PropertyType == typeof(bool)))
            .ToList();

        var columnNames = string.Join(", ", properties.Select(p => p.Name));
        var sql = $"SELECT {columnNames} FROM {_tableName}";
        
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<T>(sql);
    }

    public virtual async Task<T?> GetByIdAsync(int id)
    {
        var properties = typeof(T).GetProperties()
            .Where(p =>
                p.Name != "UserName" &&
                (p.PropertyType.IsPrimitive ||
                 p.PropertyType == typeof(string) ||
                 p.PropertyType == typeof(DateTime) ||
                 p.PropertyType == typeof(decimal) ||
                 p.PropertyType == typeof(bool)))
            .ToList();

        var columnNames = string.Join(", ", properties.Select(p => p.Name));
        // Modeldeki gerçek ID alanını bul
        var idProperty = typeof(T).GetProperties()
            .FirstOrDefault(p => p.Name.EndsWith("ID", StringComparison.OrdinalIgnoreCase) && p.PropertyType == typeof(int));
        var idColumnName = idProperty?.Name ?? "Id";

        var sql = $"SELECT {columnNames} FROM {_tableName} WHERE {idColumnName} = @Id";
        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<T>(sql, new { Id = id });
    }

    public virtual async Task<T> AddAsync(T entity)
    {
        // Modeldeki ID alanını bul
        var idProperty = typeof(T).GetProperties()
            .FirstOrDefault(p => p.Name.EndsWith("ID", StringComparison.OrdinalIgnoreCase) && p.PropertyType == typeof(int));
        var properties = typeof(T).GetProperties()
            .Where(p =>
                (idProperty == null || p.Name != idProperty.Name) &&
                p.Name != "UserName" &&
                (p.PropertyType.IsPrimitive ||
                 p.PropertyType == typeof(string) ||
                 p.PropertyType == typeof(DateTime) ||
                 p.PropertyType == typeof(decimal) ||
                 p.PropertyType == typeof(bool)))
            .ToList();

        var columnNames = string.Join(", ", properties.Select(p => p.Name));
        var parameterNames = string.Join(", ", properties.Select(p => $"@{p.Name}"));

        var sql = $@"
            INSERT INTO {_tableName} ({columnNames})
            VALUES ({parameterNames});
            SELECT CAST(SCOPE_IDENTITY() as int)";

        var parameters = new DynamicParameters();
        foreach (var prop in properties)
        {
            parameters.Add($"@{prop.Name}", prop.GetValue(entity));
        }

        using var connection = _context.CreateConnection();
        var id = await connection.QuerySingleAsync<int>(sql, parameters);
        // Get the newly created entity
        return await GetByIdAsync(id);
    }

    public virtual async Task<bool> UpdateAsync(T entity)
    {
        //Modeldeli Id Alanını bul
        var idProperty = typeof(T).GetProperties()
        .FirstOrDefault(p => p.Name.EndsWith("ID", StringComparison.OrdinalIgnoreCase) && p.PropertyType == typeof(int));
        var idColumnName = idProperty?.Name ?? "Id";

        var properties = typeof(T).GetProperties()
            .Where(p => p.Name != $"{idColumnName}")
            .Where(p => p.Name != "CreatedAt" && 
                       (!p.PropertyType.IsGenericType || !typeof(ICollection<>).IsAssignableFrom(p.PropertyType.GetGenericTypeDefinition())))
            .ToList();

        var setClause = string.Join(", ", properties.Select(p => $"{p.Name} = @{p.Name}"));
        var sql = $@"
            UPDATE {_tableName}
            SET {setClause}
            WHERE {idColumnName} = @{idColumnName}";

        using var connection = _context.CreateConnection();
        var affectedRows = await connection.ExecuteAsync(sql, entity);
        return affectedRows > 0;
    }

    public virtual async Task<bool> DeleteAsync(int id)
    {
        //Modeldeli Id Alanını bul
        var idProperty = typeof(T).GetProperties()
        .FirstOrDefault(p => p.Name.EndsWith("ID", StringComparison.OrdinalIgnoreCase) && p.PropertyType == typeof(int));
        var idColumnName = idProperty?.Name ?? "Id";

        var sql = $"DELETE FROM {_tableName} WHERE {idColumnName} = @Id";
        using var connection = _context.CreateConnection();
        var affectedRows = await connection.ExecuteAsync(sql, new { Id = id });
        return affectedRows > 0;
    }

    public virtual async Task<int> GetCountAsync()
    {
        var sql = $"SELECT COUNT(*) FROM {_tableName}";
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql);
    }
}
