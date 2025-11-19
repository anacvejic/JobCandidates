using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JobCandidates.Models.Entities
{
    public class Skill
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SkillId { get; set; }
        [MaxLength(50)]
        public required string SkillName {get;set;}
        public virtual ICollection<CandidateSkill>? CandidateSkills { get; set; }

    }
}
