using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Generic_Library_Prog24.Models
{
    public class TitleType
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public string Name { get; set; } = string.Empty;

        public List<LibraryItem> LibraryItems { get; set; } = new();
    }
}