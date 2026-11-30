// Drives moka-scroll-lock.js over a stand-in document and prints, as JSON, what the root and body styles are after each
// step. Run by ScrollLockScriptTests: node scroll-lock.mjs <path to moka-scroll-lock.js>

import { pathToFileURL } from 'node:url';

const moduleUrl = pathToFileURL(process.argv[2]).href;
let instance = 0;

// Each case gets its own copy of the module (a new URL is a new module), since the lock counts across calls.
async function run(page, steps) {
    const root = { clientWidth: page.clientWidth, style: { scrollbarGutter: page.inlineGutter ?? '' } };
    globalThis.window = { innerWidth: page.innerWidth };
    globalThis.document = { documentElement: root, body: { style: { overflow: page.bodyOverflow ?? '' } } };
    globalThis.getComputedStyle = element => ({
        scrollbarGutter: element === root ? (page.computedGutter ?? (root.style.scrollbarGutter || 'auto')) : 'auto'
    });

    const lock = await import(`${moduleUrl}?case=${instance++}`);
    const seen = [];
    for (const step of steps) {
        if (step === 'lock') lock.lockBodyScroll();
        else lock.unlockBodyScroll();
        seen.push({ gutter: root.style.scrollbarGutter, overflow: document.body.style.overflow });
    }
    return seen;
}

const scrollbar = { innerWidth: 1280, clientWidth: 1265 };
const result = {
    scrollbar: await run(scrollbar, ['lock', 'unlock']),
    stacked: await run(scrollbar, ['lock', 'lock', 'unlock', 'unlock']),
    noScrollbar: await run({ innerWidth: 1280, clientWidth: 1280 }, ['lock', 'unlock']),
    appKeepsGutter: await run({ ...scrollbar, computedGutter: 'stable both-edges' }, ['lock', 'unlock']),
    inlineGutter: await run({ ...scrollbar, inlineGutter: 'auto' }, ['lock', 'unlock']),
    bodyOverflow: await run({ ...scrollbar, bodyOverflow: 'clip' }, ['lock', 'unlock']),
    extraUnlock: await run(scrollbar, ['unlock', 'lock', 'unlock'])
};

console.log(JSON.stringify(result));
