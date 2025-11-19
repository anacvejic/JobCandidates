using JobCandidates.Data;
using JobCandidates.Models.Entities;

namespace JobCandidates
{
    public static class JobSkillInitializer
    {
        public static WebApplication SeedDB(this WebApplication app)
        {
            using (var scope = app.Services.CreateScope())
            {
                using var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                try
                {
                    context.Database.EnsureCreated();

                    var candidate = context.Candidates.FirstOrDefault();
                    if (candidate == null) {
                        context.Candidates.AddRange(
                            new Candidate() { Name = "Milos Jelic",DateOfBirth=Convert.ToDateTime("2012-06-01"),ContactNumber="38163228515",Email="milos.jelic@gmail.com"},
                            new Candidate() { Name = "Svetislav Mandic", DateOfBirth = Convert.ToDateTime("2018-02-01"), ContactNumber = "3816321289", Email = "svetislav.mandic@gmail.com" },
                            new Candidate() { Name = "Jelena Zivanovic", DateOfBirth = Convert.ToDateTime("2000-11-13"), ContactNumber = "38160981345", Email = "jelena.zivanovic@gmail.com" },
                            new Candidate() { Name = "Valentina Nesic", DateOfBirth = Convert.ToDateTime("2010-12-10"), ContactNumber = "38163118515", Email = "valentina.nesic@gmail.com" },
                            new Candidate() { Name = "Miodrag Rogic", DateOfBirth = Convert.ToDateTime("2002-05-23"), ContactNumber = "38160981345", Email = "miodrag.rogic@gmail.com" }
                            );

                        context.SaveChanges();
                    }

                    var skill = context.Skills.FirstOrDefault();
                    if(skill == null)
                    {
                        context.Skills.AddRange(
                            new Skill() { SkillName="Java Programming"},
                            new Skill() { SkillName = "Database Design" },
                            new Skill() { SkillName = "C# Programming" },
                            new Skill() { SkillName = "iOS Programming" },
                            new Skill() { SkillName = "Quality Assurance" }
                            );
                        context.SaveChanges();
                    }
                }
                catch (Exception)
                {
                    throw;
                }
                return app;
            }
        }
    }
}
