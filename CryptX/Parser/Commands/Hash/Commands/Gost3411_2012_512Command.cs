using System.CommandLine;
using CryptX.Parser.Options;

namespace CryptX.Parser.Commands.Hash.Commands
{
    internal class Gost3411_2012_512Command : Command
    {
        private readonly DataOption _data = new DataOption();
        private readonly InputOption _input = new InputOption();
        private readonly OutputOption _output = new OutputOption();

        public Gost3411_2012_512Command() : base("gost3411-2012-512", "Modern GOST hash algorithm producing a 512-bit digest")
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

                string alg = HashHelper.GetDigestAlgorithm(DigestAlgorithm.GOST3411_2012_512);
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
