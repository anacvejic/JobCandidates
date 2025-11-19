using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JobCandidates.Models.Entities
{
    public class Candidate
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CandidateId { get; set; }
        [MaxLength(50)]
        public required string Name {get;set;}
        public required DateTime DateOfBirth { get; set; }
        [MaxLength(12)]
        public required string ContactNumber { get; set; }
        public required string Email { get; set; }

        public virtual ICollection<CandidateSkill>? CandidateSkills { get; set; }

    }
}
