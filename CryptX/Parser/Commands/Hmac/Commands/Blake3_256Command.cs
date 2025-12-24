using CryptX.Parser.Commands.Hmac.Options;
using CryptX.Parser.Options;
using System.CommandLine;

namespace CryptX.Parser.Commands.Hmac.Commands
{
    internal class Blake3_256Command : Command
    {
        private readonly DataOption _data = new DataOption();
        private readonly KeyOption _key = new KeyOption();
        private readonly InputOption _input = new InputOption();
        private readonly KeyInputOption _keyInput = new KeyInputOption();
        private readonly OutputOption _output = new OutputOption();

        public Blake3_256Command() : base("blake3-256", "Modern high-performance hash algorithm producing a 256-bit digest")
        {
            Add(_data);
            Add(_key);
            Add(_input);
            Add(_keyInput);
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

            string? key = parseResult.GetValue(_key);
            if (string.IsNullOrEmpty(key))
            {
                Console.WriteLine("No HMAC key provided.");
                return;
            }

            try
            {
                string inputFormat = parseResult.GetValue(_input) ?? "plain";
                string keyInputFormat = parseResult.GetValue(_keyInput) ?? "plain";
                string outputFormat = parseResult.GetValue(_output) ?? "hex";

                byte[] inputBytes = DataConverter.GetInput(data, inputFormat);
                byte[] keyBytes = DataConverter.GetInput(key, keyInputFormat);

                string alg = HashHelper.GetDigestAlgorithm(DigestAlgorithm.BLAKE3_256);
                byte[] digest = HashHelper.HMac(alg, inputBytes, keyBytes);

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
