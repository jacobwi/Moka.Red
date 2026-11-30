/**
 * Moka.Red media queries for .NET.
 *
 * MokaMediaQueryService makes one watcher and asks it about each query the first time a component wants it. A query
 * gets one MediaQueryList and one listener however many components watch it, and .NET hears from it only when its
 * answer flips. The service counts the components on its side and lets go of a query when the last one leaves.
 */

/**
 * Makes a watcher that reports to `dotnet.OnMediaChanged(query, matches)`.
 * @param {{ invokeMethodAsync: (name: string, ...args: unknown[]) => Promise<unknown> }} dotnet
 */
export function createWatcher(dotnet) {
	const queries = new Map();

	return {
		/**
		 * Starts listening to a media query, once, and answers whether it matches now.
		 * @param {string} query
		 * @returns {boolean}
		 */
		watch(query) {
			let entry = queries.get(query);
			if (!entry) {
				const list = window.matchMedia(query);
				// A lost circuit can't hear the answer, and the next watcher asks again.
				const changed = e => dotnet.invokeMethodAsync('OnMediaChanged', query, e.matches).catch(() => { });
				list.addEventListener('change', changed);
				entry = { list, changed };
				queries.set(query, entry);
			}

			return entry.list.matches;
		},

		/** Stops listening to a media query. */
		unwatch(query) {
			const entry = queries.get(query);
			if (!entry) return;
			entry.list.removeEventListener('change', entry.changed);
			queries.delete(query);
		},

		/** Stops listening to every query. */
		dispose() {
			for (const entry of queries.values()) entry.list.removeEventListener('change', entry.changed);
			queries.clear();
		}
	};
}
