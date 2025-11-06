using System;
using System.ComponentModel.DataAnnotations;

namespace Generic_Library_Prog24.Dtos
{
    public class LibraryItemCreateDto
    {
        [Required]
        public Guid UserId { get; set; }

        // Provide the title name; the API will resolve or create a TitleType
        [Required]
        public string TitleName { get; set; } = string.Empty;

        [Required]
        [StringLength(250)]
        public string Content { get; set; } = string.Empty;
    }

    public class LibraryItemUpdateDto
    {
        [Required]
        public Guid UserId { get; set; }

        [Required]
        public string TitleName { get; set; } = string.Empty;

        [Required]
        [StringLength(250)]
        public string Content { get; set; } = string.Empty;
    }

    public class LibraryItemReadDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid TitleTypeId { get; set; }
        public string TitleName { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;

        // optional: include the owner's name for convenience
        public string? UserName { get; set; }
    }
}