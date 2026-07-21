using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace UnityLearn.CodeRunner
{
    /// <summary>
    /// Oyuncu kodundaki her döngü gövdesinin başına Guard.Step() çağrısı enjekte eder.
    /// Böylece sonsuz döngüler oyunu kilitleyemeden GuardException ile kesilir.
    /// </summary>
    public class LoopGuardRewriter : CSharpSyntaxRewriter
    {
        private static readonly StatementSyntax GuardCall =
            SyntaxFactory.ParseStatement("global::UnityLearn.CodeRunner.Guard.Step();");

        public override SyntaxNode VisitWhileStatement(WhileStatementSyntax node)
        {
            node = (WhileStatementSyntax)base.VisitWhileStatement(node);
            return node.WithStatement(InjectGuard(node.Statement));
        }

        public override SyntaxNode VisitDoStatement(DoStatementSyntax node)
        {
            node = (DoStatementSyntax)base.VisitDoStatement(node);
            return node.WithStatement(InjectGuard(node.Statement));
        }

        public override SyntaxNode VisitForStatement(ForStatementSyntax node)
        {
            node = (ForStatementSyntax)base.VisitForStatement(node);
            return node.WithStatement(InjectGuard(node.Statement));
        }

        public override SyntaxNode VisitForEachStatement(ForEachStatementSyntax node)
        {
            node = (ForEachStatementSyntax)base.VisitForEachStatement(node);
            return node.WithStatement(InjectGuard(node.Statement));
        }

        /// <summary>
        /// Gövde blok değilse ("while (x) DoIt();") bloğa çevirip başına Guard.Step() ekler.
        /// </summary>
        private static BlockSyntax InjectGuard(StatementSyntax body)
        {
            var block = body as BlockSyntax ?? SyntaxFactory.Block(body);
            return block.WithStatements(block.Statements.Insert(0, GuardCall));
        }
    }
}
