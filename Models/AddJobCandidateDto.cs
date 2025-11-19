using System.ComponentModel.DataAnnotations;

namespace JobCandidates.Models
{
    public class AddJobCandidateDto
    {
        [MaxLength(50)]
        public required string Name { get; set; }
        public required DateTime DateOfBirth { get; set; }
        [MaxLength(12)]
        public required string ContactNumber { get; set; }
        public required string Email { get; set; }
    }
}
