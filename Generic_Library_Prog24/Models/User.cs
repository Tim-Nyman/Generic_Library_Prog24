using System;
using System.Collections.Generic;

namespace Generic_Library_Prog24.Models
{
    public class User
    {
        // Primary identifier for the user
        public Guid Id { get; set; } = Guid.NewGuid();

        // Example additional property
        public string? Name { get; set; }

        // Navigation property: collection of items owned by this user
        public List<LibraryItem> LibraryItems { get; set; } = new();
    }
}