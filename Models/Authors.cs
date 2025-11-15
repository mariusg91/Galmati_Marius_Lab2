using System.ComponentModel.DataAnnotations;

namespace Galmati_Marius_Lab2.Models
{
    public class Authors
    {
        public int ID { get; set; }

        [Display(Name = "First Name")]
        public string FirstName { get; set; } = default!;

        [Display(Name = "Last Name")]
        public string LastName { get; set; } = default!;

        public string FullName => $"{FirstName} {LastName}";
    }
}