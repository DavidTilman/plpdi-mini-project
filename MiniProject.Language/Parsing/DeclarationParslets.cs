using MiniProject.Language.Lexing;
using MiniProject.Language.Structure;
using static MiniProject.Language.Lexing.TokenType;
using Type = MiniProject.Language.Structure.Type;

namespace MiniProject.Language.Parsing;

public class D_FuncParslet : IDeclarationParselet
{
    public Decl Parse(Parser parser)
    {
        parser.Expect(FUNC);
        Token name = parser.Expect(IDENTIFIER);
        parser.Expect(L_PAREN);
        IReadOnlyList<Param> ps = parser.ParseParams();
        parser.Expect(R_PAREN);
        parser.Expect(COLON);
        Type ret = parser.ParseType();
        parser.Expect(EQUALS);
        return new D_Func(name.Lexeme, ps, ret, parser.ParseBlock());
    }
}
