using System.ComponentModel.DataAnnotations;

namespace JobCandidates.Models
{
    public class AddSkillDto
    {
        [MaxLength(50)]
        public required string SkillName { get; set; }
    }
}
