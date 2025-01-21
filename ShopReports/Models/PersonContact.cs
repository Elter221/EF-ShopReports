using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopReports.Models;

[Table("person_contacts")]
public class PersonContact
{
    [Key]
    [Column("person_contact_id")]
    public int Id { get; set; }

    [Required]
    [Column("person_id")]
    [ForeignKey("Person")]
    public int PersonId { get; set; }

    [Required]
    [Column("contact_type_id")]
    [ForeignKey("ContactType")]
    public int ContactTypeId { get; set; }

    [Required]
    [Column("contact_value")]
    public string Value { get; set; }

    public Person Person { get; set; }

    public ContactType Type { get; set; }
}
