using Data.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Context
{
	public class AppDbContextFactory:IDesignTimeDbContextFactory<StoreDBContext>
	{
		public StoreDBContext CreateDbContext(string[] args)
		{
			var options = new DbContextOptionsBuilder<StoreDBContext>()
				.UseSqlite("Data Source=store.db")
				.Options;

			return new StoreDBContext(options);
		}
	}
}
