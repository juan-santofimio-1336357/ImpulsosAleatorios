using Microsoft.AspNetCore.Identity;

namespace ImpulsosAleatorios.Models
{
    public class User : IdentityUser
    {
        public int Points { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<PointsHistory> PointsHistories { get; set; } = new List<PointsHistory>();
    }
}