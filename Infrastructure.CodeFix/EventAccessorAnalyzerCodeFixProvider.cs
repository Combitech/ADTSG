using System.Collections.Immutable;
using System.Composition;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.CodeActions;

namespace Infrastructure.CodeFix
{
	[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(EventAccessorAnalyzerCodeFixProvider)), Shared]
	public class EventAccessorAnalyzerCodeFixProvider : CodeFixProvider
	{
		public sealed override ImmutableArray<string> FixableDiagnosticIds => ImmutableArray.Create("MY0002");

		public sealed override FixAllProvider GetFixAllProvider()
		{
			return WellKnownFixAllProviders.BatchFixer;
		}

		public sealed override async Task RegisterCodeFixesAsync(CodeFixContext context)
		{
			var diagnostic = context.Diagnostics[0];
			var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
			if (root == null)
				return;

			var node = root.FindNode(diagnostic.Location.SourceSpan);
			if (!(node is MethodDeclarationSyntax methodDecl))
				return;

			var isInternal = methodDecl.Modifiers.Any(m => m.IsKind(SyntaxKind.InternalKeyword));
			if (isInternal)
				return;

			context.RegisterCodeFix(
				CodeAction.Create(
					"Make method internal (MY0002)",
					c => ApplyFixAsync(context.Document, methodDecl, c),
					nameof(EventAccessorAnalyzerCodeFixProvider)),
				diagnostic);
		}

		private async Task<Document> ApplyFixAsync(Document document, MethodDeclarationSyntax methodDecl, CancellationToken cancellationToken)
		{
			var newModifiers = methodDecl.Modifiers.Where(m => !m.IsKind(SyntaxKind.PublicKeyword) && !m.IsKind(SyntaxKind.ProtectedKeyword) && !m.IsKind(SyntaxKind.PrivateKeyword) && !m.IsKind(SyntaxKind.InternalKeyword)).ToList();
			newModifiers.Insert(0, SyntaxFactory.Token(SyntaxKind.InternalKeyword));

			var newMethodDecl = methodDecl.WithModifiers(SyntaxFactory.TokenList(newModifiers));
			var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
			var newRoot = root.ReplaceNode(methodDecl, newMethodDecl);
			return document.WithSyntaxRoot(newRoot);
		}
	}
}
