using ContactsApi.DAL;
using ContactsApi.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContactsApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ContactController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]   

        public async Task<IActionResult> GetContact()
        {
            var contacts = await _context.Contacts.ToListAsync();
            return Ok(contacts);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> GetContact(int id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if(contact is null)
                return NotFound();  

            return Ok(contact);
        }


        [HttpPost]

        public async Task<IActionResult> CreateContact(Contact contact)
        {
            var result=_context.Contacts.Add(contact);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetContact), new {id=contact.Id},contact);
        }

        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateContact(int id,Contact contact)
        {
            if (id != contact.Id)
                return BadRequest();


            var con = await _context.Contacts.FindAsync(id);
            if(con is null)
                return NotFound();

            con.Name=contact.Name;
            con.Phone=contact.Phone;
            con.Email=contact.Email;

            await _context.SaveChangesAsync();

            return NoContent();

            
        }


        [HttpDelete("{id}")]

        public async Task<IActionResult> DeleteContact(int id)
        {
            var contact=await _context.Contacts.FindAsync(id);

            if (contact is null)
                return NotFound();

            _context.Contacts.Remove(contact);
            await _context.SaveChangesAsync();  
            return NoContent() ;
        } 
    }
}
