using MiniProject.Language.Lexing;
using MiniProject.Language.Parsing;
using MiniProject.Language.Structure;
using MiniProject.Language.TypeChecking;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: dimpl <program.dmp>");
    return 64;
}

string path = args[0];
if (!File.Exists(path))
{
    Console.Error.WriteLine($"File not found: {path}");
    return 66;
}

try
{
    Lexer l = new();
    Parser p = new(l.Lex(File.ReadAllText(path)));
    P_Prog prog = p.ParseProgram();
    prog.TypeCheck();
    prog.Execute();
    return 0;
}
catch (ParseException e)
{
    Console.Error.WriteLine($"Parse error: {e.Message}");
    return 65;
}
catch (TypeCheckerException e)
{
    Console.Error.WriteLine($"Type error: {e.Message}");
    return 65;
}
catch (Exception e)
{
    Console.Error.WriteLine($"Runtime error: {e.Message}");
    return 70;
}
