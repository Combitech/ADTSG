using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using Infrastructure.CodeGen;
using Microsoft.CodeAnalysis.CSharp.Testing;
using Infrastructure.EventAggregator;

namespace UnitTest.CodeGen
{
	[TestClass]
	public class EventSubscriptionGenericAnalyzerTest
	{
		[TestMethod]
		public async Task EventSubscriptionAnalyzer_GivesError()
		{
			var testCode = @"
using Infrastructure.EventAggregator; 

public class Subscriber<T>
{ 
	[EventReceiver] 
	internal void Hello(string _) 
	{
	} 
}
";
			var expected = new DiagnosticResult("MY0004", Microsoft.CodeAnalysis.DiagnosticSeverity.Error).WithSpan(4, 14, 4, 24).WithArguments("Subscriber");
			var test = new CSharpAnalyzerTest<EventSubscriptionGenericsAnalyzer, DefaultVerifier>
			{
				TestCode = testCode,
				ExpectedDiagnostics = { expected }
			};
			test.TestState.AdditionalReferences.Add(typeof(EventReceiverAttribute).Assembly);
			await test.RunAsync(TestContext.CancellationTokenSource.Token);
		}

		[TestMethod]
		public async Task Does_not_trigger_error_by_default()
		{
			var test = new CSharpAnalyzerTest<EventSubscriptionGenericsAnalyzer, DefaultVerifier>
			{
				TestCode = "",
			};
			await test.RunAsync(TestContext.CancellationTokenSource.Token);
		}

		public TestContext TestContext { get; set; }
	}
}
