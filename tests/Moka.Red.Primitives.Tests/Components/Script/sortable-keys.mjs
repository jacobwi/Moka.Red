// Moves items through MokaSortable.razor.js from the keyboard, over a small stand-in for the DOM, and prints as JSON
// what a screen reader heard, where the bar showed and what the drop told .NET. Run by MokaSortableScriptTests:
// node sortable-keys.mjs <path to MokaSortable.razor.js>
//
// The script imports moka-drag.js from where the app serves it (_content/Moka.Red.Core), which isn't where it sits in
// the source tree, so it is copied into a temporary folder beside a stand-in for that module.

import { copyFileSync, mkdirSync, mkdtempSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { pathToFileURL } from 'node:url';

class FakeElement {
	constructor(tag, attributes = {}) {
		this.tag = tag;
		this.attributes = new Map(Object.entries(attributes));
		this.children = [];
		this.parent = null;
		this.listeners = new Map();
		this.style = {};
		this.box = { left: 0, top: 0, width: 0, height: 0 };
		this.computed = {};
		this.text = '';
		this.said = [];
		this.focused = false;
		this.scrolled = 0;
	}

	get className() {
		return this.attributes.get('class') ?? '';
	}

	set className(value) {
		this.attributes.set('class', value);
	}

	get classList() {
		return { contains: name => this.className.split(/\s+/).includes(name) };
	}

	get parentElement() {
		return this.parent;
	}

	get isConnected() {
		let element = this;
		while (element.parent) element = element.parent;
		return element === page;
	}

	get dataset() {
		const out = {};
		for (const [name, value] of this.attributes) {
			if (name.startsWith('data-')) out[name.slice(5).replace(/-([a-z])/g, (_, c) => c.toUpperCase())] = value;
		}
		return out;
	}

	get textContent() {
		return this.text + this.children.map(child => child.textContent).join('');
	}

	set textContent(value) {
		this.text = value;
		this.children = [];
		if (value) this.said.push(value);
	}

	append(...children) {
		for (const child of children) {
			child.parent = this;
			this.children.push(child);
		}
	}

	remove() {
		if (!this.parent) return;
		this.parent.children = this.parent.children.filter(child => child !== this);
		this.parent = null;
	}

	getAttribute(name) {
		return this.attributes.get(name) ?? null;
	}

	setAttribute(name, value) {
		this.attributes.set(name, String(value));
	}

	removeAttribute(name) {
		this.attributes.delete(name);
	}

	hasAttribute(name) {
		return this.attributes.has(name);
	}

	// What the script asks: ".class", or ":scope > .class" with an optional [data-index="n"].
	matchesSimple(selector) {
		const match = /^\.([\w-]+)(?:\[data-index="(\d+)"\])?$/.exec(selector.trim());
		if (!match) throw new Error(`The stand-in DOM can't read ${selector}`);
		return this.classList.contains(match[1]) && (match[2] === undefined || this.getAttribute('data-index') === match[2]);
	}

	closest(selector) {
		for (let element = this; element; element = element.parent) {
			if (element.matchesSimple(selector)) return element;
		}
		return null;
	}

	querySelectorAll(selector) {
		const scoped = /^:scope\s*>\s*(.+)$/.exec(selector);
		if (!scoped) throw new Error(`The stand-in DOM can't read ${selector}`);
		return this.children.filter(child => child.matchesSimple(scoped[1]));
	}

	querySelector(selector) {
		return this.querySelectorAll(selector)[0] ?? null;
	}

	addEventListener(type, listener) {
		if (!this.listeners.has(type)) this.listeners.set(type, []);
		this.listeners.get(type).push(listener);
	}

	removeEventListener(type, listener) {
		this.listeners.set(type, (this.listeners.get(type) ?? []).filter(l => l !== listener));
	}

	dispatch(type, event) {
		for (let element = event.target; element; element = element.parent) {
			for (const listener of [...(element.listeners.get(type) ?? [])]) listener(event);
		}
	}

	getBoundingClientRect() {
		const { left, top, width, height } = this.box;
		return { left, top, width, height, right: left + width, bottom: top + height };
	}

	scrollIntoView() {
		this.scrolled++;
	}

	focus() {
		this.focused = true;
	}
}

const page = new FakeElement('html');
const body = new FakeElement('body');
page.append(body);

globalThis.document = { documentElement: page, body, createElement: tag => new FakeElement(tag) };
globalThis.getComputedStyle = element => ({ direction: 'ltr', rowGap: '8px', columnGap: '8px', ...element.computed });
globalThis.requestAnimationFrame = callback => {
	callback();
	return 1;
};

const folder = mkdtempSync(join(tmpdir(), 'moka-sortable-'));
const script = join(folder, 'Moka.Red.Primitives', 'Sortable', 'MokaSortable.razor.js');
mkdirSync(join(folder, 'Moka.Red.Primitives', 'Sortable'), { recursive: true });
mkdirSync(join(folder, 'Moka.Red.Core'), { recursive: true });
copyFileSync(process.argv[2], script);
writeFileSync(join(folder, 'Moka.Red.Core', 'moka-drag.js'),
	'export const drags = [];\n'
	+ 'export function initSortable(dotnet, container, options) { drags.push({ bound: options }); }\n'
	+ 'export function removeSortable() { drags.push({ removed: true }); }\n');
const sortable = await import(pathToFileURL(script).href);
const drag = await import(pathToFileURL(join(folder, 'Moka.Red.Core', 'moka-drag.js')).href);

const words = {
	pickedUp: 'Picked up {item}. Position {position} of {count}.',
	moving: 'Position {position} of {count}.',
	dropped: 'Dropped {item} at position {position} of {count}.',
	cancelled: '{item} stays at position {position}.',
};

// A list of items, each 100 px wide and 32 px tall with 8 px between them, down a column or along a row.
function list({ horizontal = false, rtl = false, disabled = [] } = {}) {
	for (const child of [...body.children]) child.remove();
	const theme = new FakeElement('div', { class: 'moka-root' });
	const root = new FakeElement('div', { class: 'moka-sortable' });
	if (rtl) root.computed = { direction: 'rtl' };
	theme.append(root);
	body.append(theme);
	['Alpha', 'Beta', 'Gamma', 'Delta'].forEach((name, i) => {
		const item = new FakeElement('div', {
			class: 'moka-sortable-item', 'data-index': String(i), 'data-disabled': disabled.includes(i) ? 'true' : 'false',
		});
		const offset = i * 108;
		const place = rtl ? 400 - offset : offset;
		item.box = horizontal ? { left: place, top: 0, width: 100, height: 32 } : { left: 0, top: i * 40, width: 100, height: 32 };
		const button = new FakeElement('button', { class: 'moka-sortable-item__button' });
		button.text = name;
		item.append(button);
		root.append(item);
	});
	const calls = [];
	sortable.bindSortable(root, { invokeMethodAsync: (...args) => { calls.push(args); return Promise.resolve(); } },
		{ horizontal, dragHandle: false, ...words });
	const status = theme.children.find(child => child.getAttribute('role') === 'status');
	const marker = theme.children.find(child => child.classList.contains('moka-sortable-marker'));
	const item = i => root.children[i];
	const heard = status.said;
	const press = (i, key, extra = {}) => {
		const event = {
			key, target: extra.target ?? item(i), altKey: false, ctrlKey: false, metaKey: false, prevented: false, stopped: false,
			preventDefault() { this.prevented = true; },
			stopPropagation() { this.stopped = true; },
			...extra,
		};
		root.dispatch('keydown', event);
		return event;
	};
	const bar = () => marker.style.display === 'none' ? null : {
		left: parseFloat(marker.style.left), top: parseFloat(marker.style.top),
		width: parseFloat(marker.style.width), height: parseFloat(marker.style.height),
	};
	return { root, theme, calls, item, press, bar, heard, status, marker };
}

// Picks Beta up, moves it down to the end, drops it.
const down = list();
down.press(1, ' ');
const pickedAttribute = down.item(1).hasAttribute('data-moka-picked');
down.press(1, 'ArrowDown');
const barOnce = down.bar();
down.press(1, 'ArrowDown');
const callsWhileMoving = down.calls.length;
const barAtEnd = down.bar();
const scrolledToDelta = down.item(3).scrolled;
const drop = down.press(1, ' ');

const escape = list();
escape.press(2, ' ');
escape.press(2, 'ArrowUp');
const escaped = escape.press(2, 'Escape');

const tab = list();
tab.press(0, ' ');
tab.press(0, 'End');
const tabbed = tab.press(0, 'Tab');

const home = list();
home.press(3, ' ');
home.press(3, 'Home');
home.press(3, 'Enter');

const same = list();
same.press(2, ' ');
same.press(2, 'ArrowDown');
same.press(2, 'ArrowUp');
const barBack = same.bar();
same.press(2, ' ');

const disabled = list({ disabled: [1] });
const disabledSpace = disabled.press(1, ' ');

const inner = list();
const fromButton = inner.press(1, ' ', { target: inner.item(1).children[0] });

const modified = list();
modified.press(1, ' ');
const ctrlDown = modified.press(1, 'ArrowDown', { ctrlKey: true });

const row = list({ horizontal: true });
row.press(0, ' ');
const rowDown = row.press(0, 'ArrowDown');
row.press(0, 'ArrowRight');
const rowBar = row.bar();
row.press(0, 'ArrowRight');
row.press(0, ' ');

const rtlRow = list({ horizontal: true, rtl: true });
rtlRow.press(0, ' ');
rtlRow.press(0, 'ArrowLeft');
const rtlBar = rtlRow.bar();
rtlRow.press(0, ' ');

const blurred = list();
blurred.press(1, ' ');
blurred.root.dispatch('focusout', { target: blurred.item(1) });

const focused = list();
sortable.focusItem(focused.root, 2);

const bound = list({ horizontal: true });
const leftBeforeUnbind = bound.theme.children.length;
sortable.unbindSortable(bound.root);
const leftAfterUnbind = bound.theme.children.length;
const keyAfterUnbind = bound.press(1, ' ');

rmSync(folder, { recursive: true, force: true });

console.log(JSON.stringify({
	down: {
		picked: pickedAttribute,
		barOnce,
		barAtEnd,
		callsWhileMoving,
		scrolledToDelta,
		dropPrevented: drop.prevented,
		calls: down.calls,
		heard: down.heard,
		pickedAfterDrop: down.item(1).hasAttribute('data-moka-picked'),
		barAfterDrop: down.bar(),
	},
	escape: { calls: escape.calls, heard: escape.heard.at(-1), stopped: escaped.stopped, bar: escape.bar() },
	tab: { calls: tab.calls, heard: tab.heard.at(-1), prevented: tabbed.prevented },
	home: { calls: home.calls },
	same: { calls: same.calls, barBack, heard: same.heard.at(-1) },
	disabled: { prevented: disabledSpace.prevented, picked: disabled.item(1).hasAttribute('data-moka-picked'), heard: disabled.heard },
	inner: { prevented: fromButton.prevented, picked: inner.item(1).hasAttribute('data-moka-picked') },
	modified: { prevented: ctrlDown.prevented, heard: modified.heard.length },
	row: { downPrevented: rowDown.prevented, bar: rowBar, calls: row.calls },
	rtl: { bar: rtlBar, calls: rtlRow.calls },
	blurred: { picked: blurred.item(1).hasAttribute('data-moka-picked'), heard: blurred.heard.at(-1) },
	focused: [0, 1, 2, 3].map(i => focused.item(i).focused),
	drags: drag.drags.slice(-2),
	unbind: { before: leftBeforeUnbind, after: leftAfterUnbind, keyPrevented: keyAfterUnbind.prevented },
}));
