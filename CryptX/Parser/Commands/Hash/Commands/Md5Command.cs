using System.CommandLine;
using CryptX.Parser.Options;

namespace CryptX.Parser.Commands.Hash.Commands
{
    internal class Md5Command : Command
    {
        private readonly DataOption _data = new DataOption();
        private readonly InputOption _input = new InputOption();
        private readonly OutputOption _output = new OutputOption();

        public Md5Command() : base("md5", "Widely known legacy hash algorithm producing a 128-bit digest")
        {
            Add(_data);
            Add(_input);
            Add(_output);
            SetAction(Execute);
        }

        private async Task Execute(ParseResult parseResult)
        {
            string? data = parseResult.GetValue(_data);
            if (string.IsNullOrEmpty(data))
            {
                Console.WriteLine("No input data provided.");
                return;
            }

            try
            {
                string inputFormat = parseResult.GetValue(_input) ?? "plain";
                string outputFormat = parseResult.GetValue(_output) ?? "hex";

                byte[] inputBytes = DataConverter.GetInput(data, inputFormat);

                string alg = HashHelper.GetDigestAlgorithm(DigestAlgorithm.MD5);
                byte[] digest = HashHelper.Digest(alg, inputBytes);

                string result = DataConverter.GetOutput(digest, outputFormat);

                Console.WriteLine(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
