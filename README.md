# D.I.M.P.L. — David's Imperative Mini Project Language

> **University coursework.** This was my mini-project for *Programming Language
> Principles, Design, and Implementation* (University of Birmingham, 2026/27),
> where the brief was to design and implement your own small language. It is
> published after marking as a portfolio piece. If you are taking the module,
> please don't copy it.

D.I.M.P.L. is a small, statically typed imperative language with first-class
functions and closures. It has an IMP-style core, named functions *and* lambdas,
and a type system with numeric subtyping (`Nat <: Int <: Real`). The
implementation is a lexer, a Pratt-style parser, a type checker and a tree-walking
interpreter, written in C#.

```
Var base : Int = Read;

Var addBase : (Int) -> Int = Lambda (n : Int) : Int => n + base;

Func Thrice (f : (Int) -> Int, x : Int) : Int = {
    Ret f(f(f(x)));
};

Print Thrice(addBase, 0);
```

## Running it

Needs the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```sh
dotnet run --project MiniProject.Language.CLI -- examplePrograms/factorial.dmp
```

Programs read input with `Read` from standard input. Parse and type errors are
reported before anything runs.

## What's here

| Path | What it is |
|---|---|
| `MiniProject.Language/Lexing/` | Lexer and tokens |
| `MiniProject.Language/Parsing/` | Pratt-style parser built from parselets |
| `MiniProject.Language/TypeChecking/` | Static type checker, including numeric subtyping |
| `MiniProject.Language/Structure/` | AST, values, state and the interpreter |
| `MiniProject.Language.CLI/` | Command-line runner: `dimpl <program.dmp>` |
| `examplePrograms/` | Factorial, Fibonacci, lambdas and more |
| `report/` | The written report: formal syntax, type system and operational semantics |

The [report](report/report.pdf) covers the design in full: the abstract syntax,
typing judgements, big-step operational semantics, implementation notes and
limitations.
