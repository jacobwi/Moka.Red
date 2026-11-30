// Drives moka-chart.js's clicks and keyboard grid over a small stand-in for the DOM and prints, as JSON, what each chart
// told .NET. Run by PointClickScriptTests: node point-click.mjs <path to moka-chart.js>

import { pathToFileURL } from 'node:url';
import { FakeElement, FakeSvg } from './fake-dom.mjs';

const chart = await import(pathToFileURL(process.argv[2]).href);

const wait = ms => new Promise(resolve => setTimeout(resolve, ms));
const noop = () => {};

// A .NET reference that records what it is told, answering HoverGeometry with the bytes given.
function recorder(geometry = null) {
	const calls = [];
	return {
		calls,
		invokeMethodAsync(method, ...args) {
			calls.push([method, ...args]);
			return Promise.resolve(method === 'HoverGeometry' ? geometry : null);
		}
	};
}

// A grid of parts, as a heatmap draws it: cells carrying data-i beside the surface, which lets the pointer through.
function makeGrid(options, rows = 2, cols = 3) {
	const root = new FakeElement('moka-chart');
	const view = root.appendChild(new FakeElement('moka-heatmap__view'));
	const cells = [];
	for (let i = 0; i < rows * cols; i++) cells.push(view.appendChild(new FakeElement('moka-heatmap-cell', { 'data-i': String(i) })));
	const surface = view.appendChild(new FakeElement('moka-chart-surface', {
		'data-moka-version': '1',
		'data-moka-panel': '0',
		'data-moka-count': String(rows * cols),
		'data-moka-order': 'rows',
		'data-moka-rows': String(rows),
		'data-moka-cols': String(cols)
	}));
	surface.appendChild(new FakeElement('moka-chart-overlay'));
	const grid = surface.appendChild(new FakeElement('moka-chart-surface__grid'));
	const ref = recorder();
	chart.bind(root, ref, { mode: 'column', hit: true, keys: true, ...options });
	return { root, cells, surface, grid, calls: ref.calls };
}

// A plot box with its marks and the surface over them, as a bar or line chart draws it.
function makePlot(options, count, geometry = null) {
	const root = new FakeElement('moka-chart');
	const box = root.appendChild(new FakeElement('moka-chart-plot__box'));
	box.appendChild(new FakeSvg('moka-linechart__marks'));
	const surface = box.appendChild(new FakeElement('moka-chart-surface', {
		'data-moka-version': '1',
		'data-moka-panel': '0',
		'data-moka-count': String(count)
	}));
	surface.appendChild(new FakeElement('moka-chart-overlay'));
	const grid = surface.appendChild(new FakeElement('moka-chart-surface__grid'));
	const ref = recorder(geometry);
	chart.bind(root, ref, { keys: true, ...options });
	return { root, surface, grid, calls: ref.calls };
}

// Format 1 geometry: one series, its x and y shares.
function encode(xs, ys) {
	const bytes = new Uint8Array(32 + 2 * xs.length * 2);
	const view = new DataView(bytes.buffer);
	view.setUint16(0, 1, true);
	view.setUint16(2, 1, true);
	view.setUint32(4, xs.length, true);
	view.setFloat64(8, 0, true);
	view.setFloat64(16, xs.length - 1, true);
	view.setFloat64(24, 1, true);
	let offset = 32;
	for (const share of [...xs, ...ys]) {
		view.setUint16(offset, Math.round(share * 65534), true);
		offset += 2;
	}
	return bytes;
}

const click = (target, extra = {}) => ({
	target, detail: 1, pointerType: 'mouse', clientX: 0, clientY: 0, preventDefault: noop, stopPropagation: noop, ...extra
});
const key = (target, name) => ({ target, key: name, preventDefault: noop, stopPropagation: noop });
const named = (calls, method) => calls.filter(c => c[0] === method);

const results = {};

// A tap on a cell with nothing pointed at before it: the cell's point is reported and picked.
{
	const g = makeGrid({ select: true });
	g.root.dispatch('click', click(g.cells[4], { pointerType: 'touch' }));
	await wait(20);
	results.firstTap = { active: named(g.calls, 'OnActive'), select: named(g.calls, 'OnSelect') };
	chart.unbind(g.root);
}

// A click with no position, as assistive technology sends, on a cell still finds the cell.
{
	const g = makeGrid({ select: true });
	g.root.dispatch('click', click(g.cells[2], { detail: 0, pointerType: '' }));
	await wait(20);
	results.positionless = named(g.calls, 'OnSelect');
	chart.unbind(g.root);
}

// Focus on the keyboard grid lights the first cell, so Enter picks it; then the cell the keys last lit comes back when
// the focus leaves and returns.
{
	const g = makeGrid({ select: true });
	g.root.dispatch('focusin', { target: g.grid });
	await wait(20);
	const focused = named(g.calls, 'OnActive');
	g.root.dispatch('keydown', key(g.grid, 'Enter'));
	g.root.dispatch('keydown', key(g.grid, 'ArrowRight'));
	g.root.dispatch('focusout', { target: g.grid, relatedTarget: null });
	await wait(20);
	g.calls.length = 0;
	g.root.dispatch('focusin', { target: g.grid });
	g.root.dispatch('keydown', key(g.grid, 'Enter'));
	await wait(20);
	results.keys = {
		focused,
		returned: named(g.calls, 'OnActive'),
		picked: named(g.calls, 'OnSelect')
	};
	chart.unbind(g.root);
}

// A click on bars focuses their grid and picks the column, and the focus it gave lights nothing more. Once the pointer
// has left, the first Enter lights the column the click picked and the second picks it again.
{
	const p = makePlot({ mode: 'column', select: true }, 4);
	p.root.dispatch('pointerdown', { target: p.surface, pointerType: 'mouse', button: 0, pointerId: 1, clientX: 450, clientY: 100 });
	p.root.dispatch('focusin', { target: p.grid });
	const afterClickFocus = named(p.calls, 'OnActive').length;
	p.root.dispatch('click', click(p.surface, { clientX: 450, clientY: 100 }));
	p.root.dispatch('pointerout', { target: p.surface, relatedTarget: null, pointerType: 'mouse' });
	await wait(20);
	const clicked = named(p.calls, 'OnSelect');
	p.calls.length = 0;
	p.root.dispatch('keydown', key(p.grid, 'Enter'));
	await wait(20);
	const afterFirst = { active: named(p.calls, 'OnActive'), select: named(p.calls, 'OnSelect') };
	p.root.dispatch('keydown', key(p.grid, 'Enter'));
	await wait(20);
	results.enterLights = { afterClickFocus, clicked, afterFirst, select: named(p.calls, 'OnSelect') };
	chart.unbind(p.root);
}

// Bars in even slots: a click with no move before it picks the column it landed in, worked out from where it landed.
// A click with no position picks nothing.
{
	const p = makePlot({ mode: 'column', select: true }, 4);
	p.root.dispatch('click', click(p.surface, { clientX: 450, clientY: 100 }));
	await wait(20);
	const column = named(p.calls, 'OnSelect');
	const q = makePlot({ mode: 'column', select: true }, 4);
	q.root.dispatch('click', click(q.surface, { detail: 0, pointerType: '' }));
	await wait(20);
	results.bars = { column, positionless: named(q.calls, 'OnSelect') };
	chart.unbind(p.root);
	chart.unbind(q.root);
}

// A line: the first click pulls the geometry, then picks the point nearest where it landed.
{
	const p = makePlot({ mode: 'crosshair', select: true }, 4, encode([0, 1 / 3, 2 / 3, 1], [0.2, 0.4, 0.6, 0.8]));
	p.root.dispatch('click', click(p.surface, { clientX: 390, clientY: 100 }));
	await wait(30);
	results.line = { pulled: named(p.calls, 'HoverGeometry').length, select: named(p.calls, 'OnSelect') };
	chart.unbind(p.root);
}

// A line's newest point is what the focus lights first, and the point a click picked is what it lights next time.
{
	const p = makePlot({ mode: 'crosshair', select: true }, 4, encode([0, 1 / 3, 2 / 3, 1], [0.2, 0.4, 0.6, 0.8]));
	p.root.dispatch('focusin', { target: p.grid });
	await wait(30);
	const first = named(p.calls, 'OnActive');
	p.root.dispatch('focusout', { target: p.grid, relatedTarget: null });
	p.root.dispatch('click', click(p.surface, { clientX: 10, clientY: 100 }));
	p.root.dispatch('pointerout', { target: p.surface, relatedTarget: null, pointerType: 'mouse' });
	await wait(30);
	p.calls.length = 0;
	p.root.dispatch('focusin', { target: p.grid });
	await wait(30);
	results.lineFocus = { first, again: named(p.calls, 'OnActive') };
	chart.unbind(p.root);
}

process.stdout.write(JSON.stringify(results));
process.exit(0);
