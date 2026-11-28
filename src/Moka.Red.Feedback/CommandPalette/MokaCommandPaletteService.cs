using Microsoft.Extensions.Options;
using Moka.Red.Feedback.Extensions;

namespace Moka.Red.Feedback.CommandPalette;

/// <summary>
///     Default implementation of <see cref="IMokaCommandPaletteService" />.
///     Thread-safe; maintains a list of commands and notifies subscribers when the palette toggles.
/// </summary>
public sealed class MokaCommandPaletteService : IMokaCommandPaletteService
{
	private readonly Dictionary<string, MokaCommand> _byId = new(StringComparer.Ordinal);
	private readonly object _lock = new();

	// The dictionary answers "is this Id taken?" in O(1); the list keeps registration order,
	// which is what the palette shows before the user types anything.
	private readonly List<MokaCommand> _ordered = [];
	private readonly int? _recentLimit;
	private bool _isOpen;
	private string[] _recent = [];
	private SourceRegistration[] _sources = [];

	/// <summary>A command palette service with the default <see cref="MokaFeedbackOptions.RecentCommandLimit" />.</summary>
	public MokaCommandPaletteService()
		: this(null)
	{
	}

	/// <summary>A command palette service with the app's options, the constructor dependency injection uses.</summary>
	/// <param name="options">
	///     The app's <see cref="MokaFeedbackOptions.RecentCommandLimit" />. Null takes the default of
	///     <see cref="MokaFeedbackOptions" />.
	/// </param>
	public MokaCommandPaletteService(IOptions<MokaFeedbackOptions>? options) =>
		_recentLimit = (options?.Value ?? new MokaFeedbackOptions()).RecentCommandLimit;

	/// <inheritdoc />
	public IReadOnlyList<Func<CancellationToken, Task<IReadOnlyList<MokaCommand>>>> Sources
	{
		get
		{
			lock (_lock)
			{
				return Array.ConvertAll(_sources, registration => registration.Source);
			}
		}
	}

	/// <inheritdoc />
	public IDisposable AddSource(Func<CancellationToken, Task<IReadOnlyList<MokaCommand>>> source)
	{
		ArgumentNullException.ThrowIfNull(source);

		SourceRegistration registration = new(this, source);
		lock (_lock)
		{
			_sources = [.. _sources, registration];
		}

		return registration;
	}

	private void RemoveSource(SourceRegistration registration)
	{
		lock (_lock)
		{
			_sources = Array.FindAll(_sources, candidate => !ReferenceEquals(candidate, registration));
		}
	}

	/// <inheritdoc />
	public IReadOnlyList<string> Recent
	{
		get
		{
			lock (_lock)
			{
				return _recent;
			}
		}
	}

	/// <inheritdoc />
	public event Action? RecentChanged;

	/// <inheritdoc />
	public void SetRecent(IEnumerable<string> ids)
	{
		ArgumentNullException.ThrowIfNull(ids);

		IEnumerable<string> distinct = ids.Distinct(StringComparer.Ordinal);
		string[] next = (_recentLimit is { } limit ? distinct.Take(limit) : distinct).ToArray();
		bool changed;

		lock (_lock)
		{
			changed = !_recent.AsSpan().SequenceEqual(next);
			_recent = next;
		}

		if (changed)
		{
			RecentChanged?.Invoke();
		}
	}

	/// <inheritdoc />
	public IReadOnlyList<MokaCommand> Commands
	{
		get
		{
			lock (_lock)
			{
				return _ordered.ToArray();
			}
		}
	}

	/// <inheritdoc />
	public bool IsOpen
	{
		get
		{
			lock (_lock)
			{
				return _isOpen;
			}
		}
		set => SetOpen(value);
	}

	/// <inheritdoc />
	public event Action? OnToggle;

	/// <inheritdoc />
	public void Register(MokaCommand command)
	{
		ArgumentNullException.ThrowIfNull(command);

		lock (_lock)
		{
			if (_byId.TryAdd(command.Id, command))
			{
				_ordered.Add(command);
			}
		}
	}

	/// <inheritdoc />
	public void RegisterMany(IEnumerable<MokaCommand> commands)
	{
		ArgumentNullException.ThrowIfNull(commands);

		foreach (MokaCommand command in commands)
		{
			Register(command);
		}
	}

	/// <inheritdoc />
	public void Unregister(string id)
	{
		lock (_lock)
		{
			if (_byId.Remove(id))
			{
				_ordered.RemoveAll(c => string.Equals(c.Id, id, StringComparison.Ordinal));
			}
		}
	}

	/// <inheritdoc />
	public void Open() => SetOpen(true);

	/// <inheritdoc />
	public void Close() => SetOpen(false);

	/// <inheritdoc />
	public void Toggle()
	{
		lock (_lock)
		{
			_isOpen = !_isOpen;
		}

		OnToggle?.Invoke();
	}

	// Raised outside the lock: subscribers render, and rendering can call back in.
	private void SetOpen(bool value)
	{
		bool changed;

		lock (_lock)
		{
			changed = _isOpen != value;
			_isOpen = value;
		}

		if (changed)
		{
			OnToggle?.Invoke();
		}
	}

	private sealed class SourceRegistration(MokaCommandPaletteService service, Func<CancellationToken, Task<IReadOnlyList<MokaCommand>>> source)
		: IDisposable
	{
		public Func<CancellationToken, Task<IReadOnlyList<MokaCommand>>> Source { get; } = source;

		public void Dispose() => service.RemoveSource(this);
	}
}
