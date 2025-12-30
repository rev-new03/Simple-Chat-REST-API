using Microsoft.EntityFrameworkCore;
using SimpleChatAPI.Models;
namespace SimpleChatAPI.Data  
{
    public class AppDBContext: DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
        }
        public DbSet<ChatMessage> ChatMessages { get; set; }
    }
}
