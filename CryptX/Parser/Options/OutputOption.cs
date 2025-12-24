using System.CommandLine;

namespace CryptX.Parser.Options
{
    internal class OutputOption : Option<string>
    {
        public OutputOption() : base("--output", "-o")
        {
            Description = "Specify output format: hex or base64";
        }
    }
}
