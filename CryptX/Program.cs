using System.CommandLine;
using CryptX.Parser.Commands.Hash;
using CryptX.Parser.Commands.Hmac;

Console.Title = "CryptX";

if (args.Length <= 0)
    args = new string[1] { "--help" };

RootCommand root = new("CryptX is a cross-platform cryptographic command-line toolkit with comprehensive algorithm coverage, built for speed, clarity, and extensibility.");
root.Add(new HashCommand());
root.Add(new HmacCommand());
return await root.Parse(args).InvokeAsync();