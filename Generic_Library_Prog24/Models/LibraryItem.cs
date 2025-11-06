using System;
using System.ComponentModel.DataAnnotations;

namespace Generic_Library_Prog24.Models
{
    public class LibraryItem
    {
        // Primary identifier for the library item
        public Guid Id { get; set; } = Guid.NewGuid();

        // Foreign key linking to User.Id
        public Guid UserId { get; set; }

        // Optional navigation property to the owning user
        public User? User { get; set; }

        // Foreign key linking to TitleType.Id
        public Guid TitleTypeId { get; set; }

        // Navigation property to the selected TitleType
        public TitleType? TitleType { get; set; }

        // Content of the library item (required, non-nullable, max length 250)
        [Required]
        [StringLength(250)]
        public string Content { get; set; } = string.Empty;
    }
}