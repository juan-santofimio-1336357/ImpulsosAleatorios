namespace ImpulsosAleatorios.Models
{
    public class PointsHistory
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int? OrderId { get; set; }
        public int Points { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navegación
        public User User { get; set; } = null!;
        public Order? Order { get; set; }
    }
}