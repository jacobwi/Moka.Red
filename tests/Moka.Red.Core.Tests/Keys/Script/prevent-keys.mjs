// Drives moka-keys.js's preventKeys over stand-in elements and prints, as JSON, which presses had their default
// cancelled. Run by PreventKeysScriptTests: node prevent-keys.mjs <path to moka-keys.js>

import { pathToFileURL } from 'node:url';

globalThis.Element = class {
    constructor(tag, value) {
        this.tagName = tag;
        this.value = value;
        this.isContentEditable = false;
    }

    matches(selector) {
        return selector === this.tagName.toLowerCase();
    }
};

const keys = await import(pathToFileURL(process.argv[2]).href);

const listeners = [];
const root = {
    addEventListener(type, listener) {
        if (type === 'keydown') listeners.push(listener);
    },
    querySelector() {
        return null;
    }
};

keys.preventKeys(root, [{ selector: 'input', keys: ['Enter'], unlessEmpty: true }]);

function press(value, key = 'Enter', extra = {}) {
    let cancelled = false;
    const event = {
        key,
        target: new Element('INPUT', value),
        isComposing: false,
        shiftKey: false,
        ctrlKey: false,
        altKey: false,
        metaKey: false,
        preventDefault() { cancelled = true; },
        ...extra
    };
    for (const listener of listeners) listener(event);
    return cancelled;
}

console.log(JSON.stringify({
    filled: press('nfs-host'),
    blank: press('   '),
    empty: press(''),
    otherKey: press('nfs-host', 'Tab'),
    composing: press('nfs-host', 'Enter', { isComposing: true })
}));
