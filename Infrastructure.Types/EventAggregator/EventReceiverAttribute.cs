using System;

namespace Infrastructure.EventAggregator
{
    /// <summary>
    /// Used for decorating a method that is responsible for handling received event data.
    /// </summary>
    /// <remarks>
    /// For EventAggregator subscribers, hooking up a method as event receiver is done either via:
    /// - Implementing <code>IHandle<TEvent></code>
    /// - Having a <code>private void Handle(EventType event)</code>
    /// - Having a method with arbitrary name decorated with this attribute
    /// </remarks>
    /// <example>
    /// <b>Usage:</b>
    /// @code
    /// [EventReceiver]
    /// private void MyEventHandlerOf(EventType _)
    /// {
    ///   ...
    /// }
    /// @endcode
    /// </example>
    /// @ingroup supported_attribute
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
    public class EventReceiverAttribute : Attribute { }
}
