using JobCandidates.Data;
using JobCandidates.Models;
using JobCandidates.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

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
            try
            {
                return await dbContext.Skills.ToListAsync();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("api/JobCandidate")]
        public async Task<ActionResult<Candidate>> AddJobCandidate(AddJobCandidateDto addJobCandidateDto) {


            try
            {
                var jobCandidate = new Candidate()
                {
                    Name = addJobCandidateDto.Name,
                    DateOfBirth = addJobCandidateDto.DateOfBirth,
                    ContactNumber = addJobCandidateDto.ContactNumber,
                    Email = addJobCandidateDto.Email
                };
                if (jobCandidate != null && jobCandidate.Name != "string" && jobCandidate.Email != "string" && jobCandidate.ContactNumber != "string")
                {
                    await dbContext.AddAsync(jobCandidate);
                    dbContext.SaveChanges();
                    return Ok(new { Message = "User created successfully." });
                }
                return NotFound();

            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }

        }

        [HttpDelete("api/JobCandidate/{id}")]
        public async Task<ActionResult> DelteSkillFromCandidate(int id)
        {
            var skillCandidate = await dbContext.CandidatesSkill.FindAsync(id);
            try
            {
                if (skillCandidate is null)
                {
                    return NotFound("Skill Not found");
                }

                dbContext.CandidatesSkill.Remove(skillCandidate);
                await dbContext.SaveChangesAsync();
                return Ok(new { Message = "The job candidate deleted!" });
            }
            catch (ArgumentException ex) {
                return BadRequest(ex.Message);
            }


        }


        [HttpGet("api/JobCandidate/{name}")]
        public async Task<ActionResult<Candidate>> GetCandidateByName(string name)
        {
            var candidate = await dbContext.Candidates.Where(c => c.Name.Contains(name)).FirstOrDefaultAsync();
            try
            {
                if (candidate == null)
                {
                    return NotFound("Candiate not found");
                }
                return Ok(candidate);
            }
            catch (ArgumentException ex) {

                return BadRequest(ex.Message);
            }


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
            try
            {
                if (!candidate.Equals(name) && !candidate.Equals(skill))
                {
                    return NotFound("Candidate not found!");
                }
                return Ok(candidate);
            }
            catch (ArgumentException ex) {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
       // [Route("{id:int}")]
        public async Task<ActionResult> DeleteCandidate(int id, int idSkill)
        {
            var candidate = await dbContext.Candidates.FindAsync(id);
            var candidateSkill = await dbContext.CandidatesSkill.FirstOrDefaultAsync(c => c.SkillId == idSkill);

            try
            {
                if (candidate is null)
                {
                    return NotFound("Candidate not exists");
                }
                if (candidateSkill != null) {
                    dbContext.CandidatesSkill.Remove(candidateSkill);
                    dbContext.SaveChanges();
                    dbContext.Candidates.Remove(candidate);
                }
                
                dbContext.SaveChanges();
                return Ok(new { Message = "The skill removed successfully from candidate!" });
            }
            catch (ArgumentException ex) { 
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult<Skill>> AddSkill(AddSkillDto addSkillDto)
        {
            Skill? skill = new ()
            {
                SkillName = addSkillDto.SkillName
            };

            try
            {
                if (skill is not null && !skill.SkillName.Equals("string"))
                {
                    await dbContext.Skills.AddAsync(skill);
                    dbContext.SaveChanges();
                    return Ok(new { Message = "Skill created successfully." });
                }
                else {
                    return BadRequest("Skill name must be fieled");
                }
            }
            catch (ArgumentException ex) { 
                return BadRequest(ex.Message);
            }

            
        }

        [HttpPut]
        [Route("{id:int}")]
        public async Task<ActionResult<UpdateCandidateSkillDto>> UpadateCandidateAndSkill(int id, UpdateCandidateSkillDto updateCandidateSkillDto)
        {
           var candidate = await dbContext.Candidates.FindAsync(id);
           var candidateSkill = await dbContext.CandidatesSkill.FirstOrDefaultAsync(s => s.CandidateId.Equals(id));

            try
            {
                if (candidate is null || candidateSkill is null)
                {
                    return NotFound("Employee doesn't exists!");
                }

                if (candidateSkill is not null || candidate is not null)
                {
                    candidateSkill.NameSkillCandidate = updateCandidateSkillDto.NameSkillCandidate;
                    candidateSkill.SkillId = updateCandidateSkillDto.SkillId;
                    candidate.Name = updateCandidateSkillDto.Name;
                    candidate.ContactNumber = updateCandidateSkillDto.ContactNumber;
                    candidate.Email = updateCandidateSkillDto.Email;
                    candidate.ContactNumber = updateCandidateSkillDto.ContactNumber;
                    candidate.DateOfBirth = updateCandidateSkillDto.DateOfBirth;
                    dbContext.SaveChanges();
                    return Ok(new { Message = "Candidate data successfully updated." });
                }

                return NotFound("Employee doesn't exists!");
            }
            catch (ArgumentException ex) { 
                return BadRequest(ex.Message);
            }
        }
    }
}
