using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Collections.Immutable;
using Infrastructure.EventAggregator;

namespace Infrastructure.CodeGen
{
    [Generator]
    public class EventSubscriptionGenerator : IIncrementalGenerator
    {
		public void Initialize(IncrementalGeneratorInitializationContext context)
		{
			var candidateMethods = context.SyntaxProvider.CreateSyntaxProvider(IsCandidateMethod, GetMethodInfo).Where(NotNull);
			var collected = candidateMethods.Collect();
			context.RegisterSourceOutput(collected, GenerateOutput);
		}

		private static bool IsCandidateMethod(SyntaxNode node, CancellationToken _)
		{
			var methodDeclaration = node as MethodDeclarationSyntax;
			if (methodDeclaration == null)
				return false;

			var classDecl = methodDeclaration.Parent as ClassDeclarationSyntax;
			if (IsGenericClass(classDecl))
				return false;

			foreach (var attrList in methodDeclaration.AttributeLists)
			{
				foreach (var attr in attrList.Attributes)
				{
					var name = attr.Name.ToString();
					if (name == Constants.EventReceiverAttributeName || name == nameof(EventReceiverAttribute))
						return true;
				}
			}
			return false;
		}

		private static bool IsGenericClass(ClassDeclarationSyntax classDecl)
		{
			return classDecl != null && classDecl.Arity >= 1;
		}

		private static MethodInfo GetMethodInfo(GeneratorSyntaxContext ctx, CancellationToken _)
		{
			var methodSyntax = (MethodDeclarationSyntax)ctx.Node;
			var methodSymbol = ctx.SemanticModel.GetDeclaredSymbol(methodSyntax);

			if (methodSymbol is null || methodSymbol.Parameters.Length == 0 || methodSymbol.DeclaredAccessibility != Accessibility.Internal)
				return null;

			var firstParamType = methodSymbol.Parameters[0].Type;
			var paramTypeFullName = firstParamType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
			return new MethodInfo(
				methodSymbol.ContainingType,
				methodSymbol.Name,
				paramTypeFullName
			);
		}

		private static bool NotNull(MethodInfo info) => info != null;

		private static void GenerateOutput(SourceProductionContext spc, ImmutableArray<MethodInfo> methods)
		{
			var grouped = new Dictionary<INamedTypeSymbol, List<NameType>>(SymbolEqualityComparer.Default);

			foreach (var m in methods)
			{
				if (m is null)
					continue;

				if (!grouped.TryGetValue(m.ContainingClass, out var list))
				{
					list = new List<NameType>();
					grouped[m.ContainingClass] = list;
				}

				list.Add(new NameType(m.MethodName, m.ParamType));
			}

			foreach (var kvp in grouped)
			{
				var source = GenerateCode(kvp.Key, kvp.Value);
				spc.AddSource(GenerateFileName(kvp.Key.Name), SourceText.From(source, Encoding.UTF8));
			}
		}

		public static string GenerateFileName(string className)
		{
			return $"{className}_EventSubscription.g.cs";
		}

		private static string GenerateCode(INamedTypeSymbol classSymbol, List<NameType> eventType)
        {
			return GenerateCode(classSymbol.ContainingNamespace.ToDisplayString(), classSymbol.Name, eventType.Select(x => new EventInfo(x.Name, x.Type)).ToArray());
        }

		public readonly struct EventInfo
		{
			public EventInfo(string name, string type)
			{
				Name = name;
				Type = type;
			}

			public readonly string Name;
			public readonly string Type;
		}

		public static string GenerateCode(string containingNamespace, string className, params EventInfo[] eventList)
		{
			return $@"
using Infrastructure.EventAggregator;

namespace {containingNamespace}
{{
    internal static class {className}{Constants.SubscriptionExtensionClassName}
    {{
        internal static void {Constants.SubscriptionMethodName}(this {className} target)
        {{
            {string.Join("\r\n            ", eventList.Select(x => $"Subscribe.To<{x.Type}>(target.{x.Name});"))}
        }}
    }}
}}";
		}

		public class MethodInfo
		{
			public INamedTypeSymbol ContainingClass;
			public string MethodName;
			public string ParamType;

			public MethodInfo(INamedTypeSymbol ContainingClass, string MethodName, string ParamType)
			{
				this.ContainingClass = ContainingClass;
				this.MethodName = MethodName;
				this.ParamType = ParamType;
			}
		}

		public struct NameType
		{
			public string Name;
			public string Type;
			public NameType(string Name, string Type)
			{
				this.Name = Name;
				this.Type = Type;
			}
		}
	}
}
