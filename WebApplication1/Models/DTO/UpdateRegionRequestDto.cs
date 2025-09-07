using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models.DTO
{
    public class UpdateRegionRequestDto
    {
        [Required]
        [MinLength(3, ErrorMessage = "The name inserted is too short")]
        [MaxLength(6, ErrorMessage = "The name inserted is too long")]
        public string Name { get; set; }
        [Required]
        [MinLength(3)]
        [MaxLength(6)]
        public string Code { get; set; }
        public string? RegionImageUrl { get; set; }
    }
}
