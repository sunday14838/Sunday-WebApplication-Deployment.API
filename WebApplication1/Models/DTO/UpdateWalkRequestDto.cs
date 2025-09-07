using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models.DTO
{
    public class UpdateWalkRequestDto
    {
        [Required]
        [MinLength(3)]
        [MaxLength(6)]
        public string Name { get; set; }
        [Required]
        [MinLength(10)]
        [MaxLength(100)]
        public string Description { get; set; }
        [Required]
        [Range(0, 200)]
        public double LengthInKm { get; set; }
        public string? WalkImageUrl { get; set; }
        public Guid DifficultyId { get; set; }
        public Guid RegionId { get; set; }
    }
}
