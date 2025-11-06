using System;

namespace Generic_Library_Prog24.Dtos
{
    public class TitleTypeReadDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int LibraryItemsCount { get; set; }
    }
}