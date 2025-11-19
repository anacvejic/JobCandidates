using JobCandidates.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace JobCandidates.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<CandidateSkill> CandidatesSkill { get; set; }
    }
}
