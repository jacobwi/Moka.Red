using System.Diagnostics;
using System.Reflection;
using Moka.Red.Core.Base;

namespace Moka.Red.Mcp;

/// <summary>
///     Says when the local build this server was copied from has moved on. run-local.ps1 starts the server from a copy of
///     the newest build and names the build folder in <c>MOKA_RED_MCP_BUILDS</c>; a session keeps the server it started
///     with, so after the next build its answers describe an older Moka.Red than the code beside it. Without the
///     variable (a packed or <c>dnx</c> server) there is nothing to compare and nothing is said.
/// </summary>
internal static class LocalBuildCheck
{
	private const string BuildsVariable = "MOKA_RED_MCP_BUILDS";

	private static readonly TimeSpan Fresh = TimeSpan.FromSeconds(30);

	private static readonly Lock Gate = new();

	private static (DateTime Read, string? Note) _last = (DateTime.MinValue, null);

	internal static string OwnBuild { get; } =
		typeof(MokaComponentBase).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "";

	/// <summary>A line telling the session to reconnect, or null while this server is the newest build.</summary>
	internal static string? NoteIfStale()
	{
		string? folder = Environment.GetEnvironmentVariable(BuildsVariable);
		if (string.IsNullOrWhiteSpace(folder))
		{
			return null;
		}

		lock (Gate)
		{
			if (DateTime.UtcNow - _last.Read < Fresh)
			{
				return _last.Note;
			}

			_last = (DateTime.UtcNow, Note(OwnBuild, NewestBuild(folder)));
			return _last.Note;
		}
	}

	/// <summary>The note for this server's build stamp against the newest local one; null when they're the same.</summary>
	internal static string? Note(string own, string? newest)
	{
		if (string.IsNullOrEmpty(newest) || string.IsNullOrEmpty(own) || string.Equals(own, newest, StringComparison.Ordinal))
		{
			return null;
		}

		return $"Note: this server describes Moka.Red {Plain(own)}, and a newer local build ({Plain(newest)}) exists. "
		       + "Reconnect the moka-red MCP server (/mcp) to load it.";
	}

	// The version a reader knows, with the commit kept short: "0.12.12 (c12b6ae)".
	private static string Plain(string stamp)
	{
		string[] parts = stamp.Split('+', 2);
		return parts.Length == 2 && parts[1].Length >= 7 ? $"{parts[0]} ({parts[1][..7]})" : parts[0];
	}

	// The informational version of Moka.Red.Core in the newest complete build under the folder, as run-local.ps1 picks it.
	private static string? NewestBuild(string folder)
	{
		if (!Directory.Exists(folder))
		{
			return null;
		}

		// A build writing into bin while this reads it can move a file away mid-scan. The note is a courtesy, so a scan
		// that fails says nothing this time and the next call looks again.
		try
		{
			string? newest = Directory.EnumerateFiles(folder, "Moka.Red.Mcp.runtimeconfig.json", SearchOption.AllDirectories)
				.Select(Path.GetDirectoryName)
				.OfType<string>()
				.Select(build => Path.Combine(build, "Moka.Red.Core.dll"))
				.Where(File.Exists)
				.OrderByDescending(File.GetLastWriteTimeUtc)
				.FirstOrDefault();

			return newest is null ? null : FileVersionInfo.GetVersionInfo(newest).ProductVersion;
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
		{
			return null;
		}
	}
}
