using JobCandidates.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace JobCandidates.Models
{
    public class CandidatesWithJob
    {

        [Key]
        public int CandidateId { get; set; }
        [MaxLength(50)]
        public required string Name { get; set; }
        public required DateTime DateOfBirth { get; set; }
        [MaxLength(12)]
        public required string ContactNumber { get; set; }
        public required string Email { get; set; }
        [MaxLength(50)]
        public required string NameSkillCandidate { get; set; }

        public CandidateSkill? CandidateSkill { get; set; }

        public CandidatesWithJob(string name, DateTime dateOfBirth, string contactNumber, string email, string nameSkillCandidate)
        {
            Name = name;
            DateOfBirth = dateOfBirth;
            ContactNumber = contactNumber;
            Email = email;
            NameSkillCandidate = nameSkillCandidate;
        }

        public CandidatesWithJob()
        {
        }
    }
}
