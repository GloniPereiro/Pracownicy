using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crud.EF
{
    public class ProductContextFactory : IDesignTimeDbContextFactory<ProductDBContext>
    {
        public ProductDBContext CreateDbContext(string[] args = null)
        {
            var options = new DbContextOptionsBuilder<ProductDBContext>();
            options.UseSqlServer(
                @"Server=localhost\SQLEXPRESS; Database=Zadanie2; Trusted_Connection=True; TrustServerCertificate=True;",
                sqlOptions => {
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,         // Maksymalna liczba ponownych prób
                        maxRetryDelay: TimeSpan.FromSeconds(10), // Opóźnienie między próbami
                        errorNumbersToAdd: null
                    );
                }
                
              
                );

            return new ProductDBContext(options.Options);
        }
    }
}
