using JobCandidates.Data;
using JobCandidates.Models;
using JobCandidates.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;
using Microsoft.EntityFrameworkCore;

namespace JobCandidates.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobCandidateController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        public JobCandidateController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Skill>>> GetSkill()
        {
            return await dbContext.Skills.ToListAsync();
        }

        [HttpPost("api/JobCandidate")]
        public async Task<ActionResult<Candidate>> AddJobCandidate(AddJobCandidateDto addJobCandidateDto){
            var jobCandidate = new Candidate() { 
                Name = addJobCandidateDto.Name,
                DateOfBirth = addJobCandidateDto.DateOfBirth,
                ContactNumber = addJobCandidateDto.ContactNumber ,
                Email = addJobCandidateDto.Email
            };
            await dbContext.AddAsync(jobCandidate);
            dbContext.SaveChanges();
            return Ok(new { Message = "User created successfully." });
        }

        [HttpDelete("api/JobCandidate/{id}")]
        public async Task<ActionResult> DelteSkillFromCandidate(int id)
        {
            var skillCandidate = await dbContext.CandidatesSkill.FindAsync(id);
            if (skillCandidate is null)
            {
                return NotFound("Skill Not found");
            }
            dbContext.CandidatesSkill.Remove(skillCandidate);
            await dbContext.SaveChangesAsync();
            return Ok(new { Message = "The job candidate deleted!" });
        }


        [HttpGet("api/JobCandidate/{name}")]
        public async Task<ActionResult<Candidate>> GetCandidateByName(string name)
        {
            var candidate = await dbContext.Candidates.Where(c => c.Name.Contains(name)).FirstOrDefaultAsync();
            if (candidate is null)
            {
                return NotFound("Candidate not exists");
            }
            return candidate;
        }

        [HttpGet("{name, skill}")]
        public IActionResult GetCanditaesWithSkill(string name, string skill)
        {
            var candidate = from can in dbContext.Candidates
                            join canjob in dbContext.CandidatesSkill on can.CandidateId equals canjob.CandidateId
                            where can.Name == name && canjob.NameSkillCandidate == skill
                            select new CandidatesWithJob()
                            {
                                CandidateId = can.CandidateId,
                                Name = can.Name,
                                ContactNumber = can.ContactNumber,
                                Email = can.Email,
                                DateOfBirth = can.DateOfBirth,
                                NameSkillCandidate = canjob.NameSkillCandidate
                            };

            return Ok(candidate);
        }

        [HttpDelete]
        [Route("{id:int}")]
        public IActionResult DeleteCandidate(int id)
        {
            var candidate = dbContext.Candidates.Find(id);
            var candidateSkill = dbContext.CandidatesSkill.Find(id);

            if (candidate is null)
            {
                return NotFound("Candidate not exists");
            }

            if (candidateSkill != null)
            {
                dbContext.CandidatesSkill.Remove(candidateSkill);
                dbContext.SaveChanges();
            }

            dbContext.Candidates.Remove(candidate);
            dbContext.SaveChanges();
            return Ok();
        }

        [HttpPost]
        public IActionResult AddSkill(AddSkillDto addSkillDto)
        {
            var skill = new Skill()
            {
                SkillName = addSkillDto.SkillName
            };

            dbContext.Skills.Add(skill);
            dbContext.SaveChanges();
            return Ok(skill);
        }

        [HttpPut]
        [Route("{id:int}")]
        public IActionResult UpadateCandidateAndSkill(int id, UpdateCandidateSkillDto updateCandidateSkillDto)
        {
            var candidate = dbContext.Candidates.Find(id);
            if (candidate == null)
            {
                return NotFound("Employee doesn't exists!");
            }
            var candidateSkill = dbContext.CandidatesSkill.Where(s => s.CandidateId.Equals(id)).ToList().First();
            if(candidateSkill != null)
            {
                candidateSkill.NameSkillCandidate = updateCandidateSkillDto.NameSkillCandidate;
                candidateSkill.SkillId = updateCandidateSkillDto.SkillId;
                dbContext.SaveChanges();
            }

            candidate.Name = updateCandidateSkillDto.Name;
            candidate.ContactNumber = updateCandidateSkillDto.ContactNumber;
            candidate.Email = updateCandidateSkillDto.Email;
            candidate.ContactNumber = updateCandidateSkillDto.ContactNumber;
            candidate.DateOfBirth = updateCandidateSkillDto.DateOfBirth;
            dbContext.SaveChanges();
            return Ok(candidate);
        }
    }
}
