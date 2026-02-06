using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace mapp.Data;

public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        
        // Esto no va a estar aca cuando stemos en produccion, lo ideal es que lo lea de las variables de entorno
        // pero para trabajar mas simple en local lo dejo hardcodeado
        var connectionString = "Server=localhost;Port=3306;Database=mappdb;User=mappuser;Password=mapppassword;";
        
        optionsBuilder.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 21)));
        
        return new ApplicationDbContext(optionsBuilder.Options);
    }
}
