// Drives moka-media.js's watcher over a stand-in window.matchMedia and prints, as JSON, what .NET heard and how many
// listeners each query has after each step. Run by MediaScriptTests: node media.mjs <path to moka-media.js>

import { pathToFileURL } from 'node:url';

const lists = new Map();
globalThis.window = {
    matchMedia(query) {
        let list = lists.get(query);
        if (!list) {
            list = {
                matches: query.includes('1000px'),
                listeners: new Set(),
                addEventListener(type, listener) { if (type === 'change') this.listeners.add(listener); },
                removeEventListener(type, listener) { if (type === 'change') this.listeners.delete(listener); }
            };
            lists.set(query, list);
        }

        return list;
    }
};

// The browser fires change only when the answer flips.
function flip(query, matches) {
    const list = lists.get(query);
    list.matches = matches;
    for (const listener of list.listeners) listener({ matches });
}

const listeners = query => lists.get(query)?.listeners.size ?? 0;

const heard = [];
const dotnet = {
    invokeMethodAsync(name, ...args) {
        heard.push([name, ...args]);
        return Promise.resolve();
    }
};

const media = await import(pathToFileURL(process.argv[2]).href);
const watcher = media.createWatcher(dotnet);
const wide = '(min-width: 1000px)';
const narrow = '(max-width: 720px)';

const result = {};
result.firstAnswer = watcher.watch(wide);
result.secondAnswer = watcher.watch(wide);
result.listenersAfterTwoWatches = listeners(wide);
result.narrowAnswer = watcher.watch(narrow);

flip(wide, false);
result.heardAfterFlip = [...heard];

watcher.unwatch(wide);
result.listenersAfterUnwatch = listeners(wide);
flip(wide, true);
result.heardAfterUnwatchedFlip = heard.length;

watcher.dispose();
result.listenersAfterDispose = listeners(narrow);

console.log(JSON.stringify(result));
