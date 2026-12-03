namespace MiniProject.Language.Lexing;

public enum TokenType
{
    PLUS, SUB, MULT, DIV, MOD, LT, LEQ, EQ, NEQ, GEQ, GT, OR, AND,
    NAT_TYPE, INT_TYPE, REAL_TYPE, BOOL_TYPE,
    NAT_LIT, REAL_LIT, TRUE_LIT, FALSE_LIT,
    IDENTIFIER,
    L_PAREN, R_PAREN, L_BRACE, R_BRACE, COMMA, COLON, SEMICOLON, QUESTION, ARROW, FAT_ARROW, EQUALS,
    ASSIGN, VAR, WHILE, IF, ELSE, RET, PRINT, FUNC, LAMBDA, READ, EOF
}

public record Token(TokenType Type, string Lexeme);
