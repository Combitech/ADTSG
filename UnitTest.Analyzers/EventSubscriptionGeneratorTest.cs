using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using Infrastructure.CodeGen;
using Microsoft.CodeAnalysis.Text;
using Infrastructure.EventAggregator;
using System.Text;
using Microsoft.CodeAnalysis.CSharp.Testing;

namespace UnitTest.CodeGen
{
	[TestClass]
	public class EventSubscriptionGeneratorTest
	{
		[TestMethod]
		public async Task GeneratesSubscriptionMethod()
		{
			var generatorNamespace = $"{nameof(Infrastructure)}.{nameof(Infrastructure.CodeGen)}";
			const string containingNamespace = "Hello";
			const string className = "Target";
			const string eventTypeName = "MyEvent";
			EventSubscriptionGenerator.EventInfo[] events =
			{
				new EventSubscriptionGenerator.EventInfo("OnMyEvent", $"global::{containingNamespace}.{eventTypeName}")
			};
			var expectedCode = EventSubscriptionGenerator.GenerateCode(containingNamespace, className, events);
			var expectedDiagnostic = new DiagnosticResult("CS0103", Microsoft.CodeAnalysis.DiagnosticSeverity.Error).WithSpan("Infrastructure.CodeGen\\Infrastructure.CodeGen.EventSubscriptionGenerator\\Target_EventSubscription.g.cs", 10, 13, 10, 22).WithArguments("Subscribe");
			var test = new CSharpSourceGeneratorTest<EventSubscriptionGenerator, DefaultVerifier>
			{
				TestState =
				{
					AdditionalReferences = { typeof(EventReceiverAttribute).Assembly },
					Sources =
					{
						$$"""
							using Infrastructure.EventAggregator;
							namespace {{containingNamespace}} {
								public class {{eventTypeName}} {}
								public class {{className}} 
								{
									public {{className}}()
									{
										this.{{Constants.SubscriptionMethodName}}();
									}

									[{{nameof(EventReceiverAttribute)}}]
									internal void {{events[0].Name}}({{eventTypeName}} _)
									{
									}
								}
							}
						""",
					},
					GeneratedSources =
					{
						($"{generatorNamespace}\\{generatorNamespace}.{nameof(EventSubscriptionGenerator)}\\{EventSubscriptionGenerator.GenerateFileName(className)}", SourceText.From(expectedCode, Encoding.UTF8)),
					},
					ExpectedDiagnostics = {expectedDiagnostic}
				},
			};
			await test.RunAsync(TestContext.CancellationTokenSource.Token);
		}

		[TestMethod]
		public async Task DoesNotGenerateForGenerics()
		{
			const string containingNamespace = "Hello";
			const string className = "Target";
			const string eventTypeName = "MyEvent";
			EventSubscriptionGenerator.EventInfo[] events =
			{
				new EventSubscriptionGenerator.EventInfo("OnMyEvent", $"global::{containingNamespace}.{eventTypeName}")
			};
			var test = new CSharpSourceGeneratorTest<EventSubscriptionGenerator, DefaultVerifier>
			{
				TestState =
				{
					AdditionalReferences = { typeof(EventReceiverAttribute).Assembly },
					Sources =
					{
						$$"""
							using Infrastructure.EventAggregator;
							namespace {{containingNamespace}} {
								public class {{eventTypeName}} {}
								public class {{className}}<T>
								{
									public {{className}}()
									{
									}

									[{{nameof(EventReceiverAttribute)}}]
									internal void {{events[0].Name}}({{eventTypeName}} _)
									{
									}
								}
							}
						""",
					},
				},
			};
			await test.RunAsync(TestContext.CancellationTokenSource.Token);
		}

		[TestMethod]
		public async Task DoesNotGenerateEmpty()
		{
			var test = new CSharpSourceGeneratorTest<EventSubscriptionGenerator, DefaultVerifier>
			{
				TestState =
				{
					Sources = { "" }
				},
			};
			await test.RunAsync(TestContext.CancellationTokenSource.Token);
		}

		public TestContext TestContext { get; set; }
	}
}
