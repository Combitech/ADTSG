[![NuGet](https://img.shields.io/nuget/v/ADTSG)](https://www.nuget.org/packages/ADTSG)

Project containing code generation for AWOS7 event driven Infrastructure.

Prerequisites:
For a consumer of this project the following type is required to be defined:

```
namespace Infrastructure.EventAggregator
{
    /// <summary>
    /// Convenience class that simplifies the ServiceLocator.Resolve<IEventAggregator>().Subscribe harang
    /// </summary>
    public static class Subscribe
    {
        public static void To<T>(Action<T> eventType)
        {
		}

		public static void To<T>(Func<T, Task> eventType)
		{
		}

		public static void UnsubscribeFromEvents(this object subscriber)
        {
        }
    }
}
```