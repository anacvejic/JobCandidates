using System.ComponentModel.DataAnnotations;

namespace JobCandidates.Models
{
    public class AddCandidateSkillDto
    {
        [MaxLength(50)]
        public required string NameSkillCandidate { get; set; }
        public required int CandidateId { get; set; } //Foreign Key
        public required int SkillId { get; set; } //Foreign Key
    }
}
