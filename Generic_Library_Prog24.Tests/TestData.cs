using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generic_Library_Prog24.Tests
{
    public static class TestData
    {
        // 100 positive new-title cases
        public static IEnumerable<object[]> NewTitles100 =>
            Enumerable.Range(1, 100).Select(i => new object[] { $"NewTitle_{i}", $"New content {i}" });

        // 100 positive existing-title cases (we'll seed a TitleType with these names)
        public static IEnumerable<object[]> ExistingTitles100 =>
            Enumerable.Range(1, 100).Select(i => new object[] { $"ExistingTitle_{i}", $"Existing content {i}" });

        // 50 user names (for user creation tests)
        public static IEnumerable<object[]> UserNames50 =>
            Enumerable.Range(1, 50).Select(i => new object[] { $"UserName_{i}" });

        // 50 negative title cases used for user-not-found scenarios
        public static IEnumerable<object[]> NegTitles50 =>
            Enumerable.Range(1, 50).Select(i => new object[] { $"NegTitle_{i}", $"Neg content {i}" });
    }
}

