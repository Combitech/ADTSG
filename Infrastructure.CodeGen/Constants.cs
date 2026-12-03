using Infrastructure.EventAggregator;

namespace Infrastructure.CodeGen
{
	public static class Constants
	{
		public static readonly string EventReceiverAttributeName = $"{nameof(EventReceiverAttribute).Replace("Attribute", "")}";
		public const string SubscriptionMethodName = "SubscribeToEvents";
		public const string SubscriptionExtensionClassName = "EventExtensions";
	}
}
