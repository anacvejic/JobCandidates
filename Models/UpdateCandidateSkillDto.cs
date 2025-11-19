using System.ComponentModel.DataAnnotations;

namespace JobCandidates.Models
{
    public class UpdateCandidateSkillDto
    {
        [MaxLength(50)]
        public required string Name { get; set; }
        public required DateTime DateOfBirth { get; set; }
        [MaxLength(12)]
        public required string ContactNumber { get; set; }
        public required string Email { get; set; }
        [MaxLength(50)]
        public required string NameSkillCandidate { get; set; }
        public required int SkillId { get; set; } 
    }
}
