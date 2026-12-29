using System;
using System.Collections.Generic;

namespace GrappleGame.Architecture.Core
{
	public interface IEventBus
	{
		void Publish<T>(T evt);
		IDisposable Subscribe<T>(Action<T> handler);
	}

	/// <summary>
	/// Простой типизированный event bus на основе делегатов.
	/// Живёт в ProjectContext и переживает смену сцен.
	/// </summary>
	public sealed class EventBus : IEventBus
	{
		readonly Dictionary<Type, Delegate> _handlers = new();

		public void Publish<T>(T evt)
		{
			if (!_handlers.TryGetValue(typeof(T), out var handlers))
			{
				return;
			}

			(handlers as Action<T>)?.Invoke(evt);
		}

		public IDisposable Subscribe<T>(Action<T> handler)
		{
			if (handler == null)
			{
				throw new ArgumentNullException(nameof(handler));
			}

			_handlers.TryGetValue(typeof(T), out var existing);
			_handlers[typeof(T)] = (existing as Action<T>) + handler;
			return new Subscription<T>(this, handler);
		}

		void Unsubscribe<T>(Action<T> handler)
		{
			if (!_handlers.TryGetValue(typeof(T), out var existing))
			{
				return;
			}

			var updated = (existing as Action<T>) - handler;
			if (updated == null)
			{
				_handlers.Remove(typeof(T));
			}
			else
			{
				_handlers[typeof(T)] = updated;
			}
		}

		sealed class Subscription<T> : IDisposable
		{
			readonly EventBus _bus;
			Action<T> _handler;

			public Subscription(EventBus bus, Action<T> handler)
			{
				_bus = bus;
				_handler = handler;
			}

			public void Dispose()
			{
				if (_handler == null)
				{
					return;
				}

				_bus.Unsubscribe(_handler);
				_handler = null;
			}
		}
	}
}
