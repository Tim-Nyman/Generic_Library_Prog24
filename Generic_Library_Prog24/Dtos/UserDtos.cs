using System;
using System.ComponentModel.DataAnnotations;

namespace Generic_Library_Prog24.Dtos
{
    public class UserCreateDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;
    }

    public class UserReadDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int LibraryItemsCount { get; set; }
    }
}