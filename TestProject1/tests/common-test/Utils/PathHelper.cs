
namespace TestProject1.tests.common_test.Utils
{
    public static class PathHelper
    {
        /// <summary>
        /// Resolve relative path to working dir, base dir.
        /// </summary>
        public static string ResolvePath(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new ArgumentException("Path is null or empty", nameof(input));

            input = input.Replace("/", Path.DirectorySeparatorChar.ToString());

            // 1) Absolute
            if (Path.IsPathRooted(input) && File.Exists(input))
                return Path.GetFullPath(input);

            // 2) WorkDirectory (NUnit)
            var cand = Path.Combine(TestContext.CurrentContext.WorkDirectory, input);
            if (File.Exists(cand)) return Path.GetFullPath(cand);

            // 3) BaseDirectory
            cand = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, input);
            if (File.Exists(cand)) return Path.GetFullPath(cand);

            // 4) Find parent folder 'tests' to set to input
            var dir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (dir != null)
            {
                var testsDir = Path.Combine(dir.FullName, "tests");
                if (Directory.Exists(testsDir))
                {
                    var fromTestsRoot = Path.Combine(dir.FullName, input);
                    if (File.Exists(fromTestsRoot)) return Path.GetFullPath(fromTestsRoot);

                    var fromUnderTests = Path.Combine(testsDir, Path.GetFileName(input));
                    if (File.Exists(fromUnderTests)) return Path.GetFullPath(fromUnderTests);
                }

                // Combine path
                var tryHere = Path.Combine(dir.FullName, input);
                if (File.Exists(tryHere)) return Path.GetFullPath(tryHere);

                dir = dir.Parent;
            }

            throw new FileNotFoundException($"File not found: {input}");
        }

    }
}
