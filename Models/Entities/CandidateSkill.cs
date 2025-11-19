using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace JobCandidates.Models.Entities
{
    public class CandidateSkill
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CandidateSkillId { get; set; }
        [MaxLength(50)]
        public required string NameSkillCandidate { get; set; }
        public required int CandidateId { get; set; } //Foreign Key
        public required int SkillId { get; set; } //Foreign Key
        public virtual required Candidate Candidate { get; set; } //References navigation proprety
        public virtual required Skill Skill { get; set; } //References navigation proprety
    }
}
