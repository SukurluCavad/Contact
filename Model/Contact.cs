using System.ComponentModel.DataAnnotations;

namespace ContactsApi.Model
{
    public class Contact
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = "";

        [Required]
        [Phone]
        [MaxLength(30)]
        public string Phone { get; set; }


        [EmailAddress]
        [MaxLength(200)]
        public string Email { get; set; } = "";

    }
}
