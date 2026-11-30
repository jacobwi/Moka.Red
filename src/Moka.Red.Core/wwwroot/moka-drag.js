/**
 * Moka.Red - Centralized drag/resize/drop utilities.
 * All pointer-based interactions share this module to avoid code duplication.
 *
 * Usage from Blazor:
 *   var module = await JSRuntime.InvokeAsync<IJSObjectReference>("import",
 *     "./_content/Moka.Red.Core/moka-drag.js");
 *   await module.InvokeVoidAsync("makeDraggable", dotNetRef, element, handle, options);
 */

// The keyboard helpers live in moka-keys.js and are re-exported so a component that already
// imports this module can use them.
export { bindActivation, preventKeys } from './moka-keys.js';

// Copying lives in moka-copy.js, which copies inside the click itself. This name stays for code that imported it here,
// but a copy made after a round trip to .NET is one Safari, iOS and Firefox refuse.
export { copyText as copyToClipboard } from './moka-copy.js';

// ─── DRAGGABLE ──────────────────────────────────────────────
// Makes an element movable by dragging a handle.
// The element should have position: fixed or absolute, and is placed with left and top. A transform
// that also moves it, such as MokaDialog's translate(-50%, -50%) centering, is dropped on the first
// move and its offset written into left and top, so the element stays under the pointer.
// The callback gets the left and top the drag wrote, and only runs when the element moved.

export function makeDraggable(dotNetRef, element, handle, options) {
	if (!element || !handle) return;
	if (handle._mokaDrag) return; // prevent double-attach

	const opts = options || {};
	const callbackMethod = opts.callbackMethod || 'OnDragMoved';
	const bounds = opts.bounds !== false; // default true - constrain to viewport

	function onPointerDown(e) {
		if (e.button !== 0) return;
		// Don't initiate drag on interactive children (buttons, inputs, links)
		if (e.target.closest('button, input, select, textarea, a, [role="button"]')) return;

		e.preventDefault();

		const rect = element.getBoundingClientRect();
		const offsetX = e.clientX - rect.left;
		const offsetY = e.clientY - rect.top;

		// Where left: 0, top: 0 puts the element on screen, set by the first move. A press that
		// never moves leaves the element and its styles alone.
		let origin = null;

		document.body.style.userSelect = 'none';
		handle.style.cursor = 'grabbing';

		function onPointerMove(e) {
			origin ??= placeByLeftTop(element, rect);

			let x = e.clientX - offsetX;
			let y = e.clientY - offsetY;

			if (bounds) {
				// Keep at least 40px visible on each edge, inside the page's scrollbars
				x = Math.max(-rect.width + 40, Math.min(document.documentElement.clientWidth - 40, x));
				y = Math.max(0, Math.min(document.documentElement.clientHeight - 40, y));
			}

			element.style.left = (x - origin.x) + 'px';
			element.style.top = (y - origin.y) + 'px';
		}

		// A cancelled pointer (the browser took the touch for a gesture) ends the drag where it is.
		// Without it the listeners stayed, and the next mouse move dragged with no button held.
		function onPointerUp() {
			document.removeEventListener('pointermove', onPointerMove);
			document.removeEventListener('pointerup', onPointerUp);
			document.removeEventListener('pointercancel', onPointerUp);
			document.body.style.userSelect = '';
			handle.style.cursor = '';

			if (dotNetRef && origin) {
				dotNetRef.invokeMethodAsync(callbackMethod,
					parseFloat(element.style.left), parseFloat(element.style.top));
			}
		}

		document.addEventListener('pointermove', onPointerMove);
		document.addEventListener('pointerup', onPointerUp);
		document.addEventListener('pointercancel', onPointerUp);
	}

	handle.addEventListener('pointerdown', onPointerDown);
	handle._mokaDrag = {
		destroy: () => {
			handle.removeEventListener('pointerdown', onPointerDown);
			delete handle._mokaDrag;
		}
	};
}

export function removeDraggable(handle) {
	handle?._mokaDrag?.destroy();
}

// Hands the element's placement to left and top alone and keeps it where it is on screen. Returns
// the viewport position of left: 0, top: 0: left and top count from the containing block and the
// margin edge, while the pointer and getBoundingClientRect count from the viewport. It is measured
// rather than read back from the computed left and top, which come rounded and can be a
// percentage. Nothing paints in between, so the element never shows at 0, 0.
function placeByLeftTop(element, onScreen) {
	const style = element.style;
	if (getComputedStyle(element).transform !== 'none') style.transform = 'none';

	// Left and top place it from here on. A right or bottom inset left in place stretched it between the two, so they
	// go, and a size they gave it is kept.
	style.right = 'auto';
	style.bottom = 'auto';
	style.left = '0px';
	style.top = '0px';
	const zero = element.getBoundingClientRect();
	if (Math.abs(zero.width - onScreen.width) > 0.5) style.width = onScreen.width + 'px';
	if (Math.abs(zero.height - onScreen.height) > 0.5) style.height = onScreen.height + 'px';
	const origin = { x: zero.left, y: zero.top };

	style.left = (onScreen.left - origin.x) + 'px';
	style.top = (onScreen.top - origin.y) + 'px';
	return origin;
}

// ─── RESIZABLE ──────────────────────────────────────────────
// Makes an element resizable by dragging a splitter/handle.
// Used for dock panel splitters, resizable panels, etc.
//
// options.target picks what the drag sizes:
//   'track' (default) rewrites the grid track the element sits in, which is what a dock panel
//     needs, and sizes the element itself only when it is not a grid item or its track cannot be
//     located.
//   'element' always sizes the element and never touches a grid around it (MokaResizable). The
//     size stays inline after the drag, so there is no flash back before Blazor renders it, and
//     the callback gets the size the element rendered at: its own CSS min and max can still stop
//     it short of the pointer, for instance a calc() limit that resolveLength does not read.
// options.min and options.max are CSS lengths; see resolveLength.
// options.applySize takes over writing the size, for a size the element reads from elsewhere, such as a custom
// property every cell of a column shares. It has to be a function, so only a module calling this itself can pass it.
// Only the primary button starts a drag, and the handle needs touch-action: none in its CSS, or a
// touch drag scrolls the page instead.
// options.keyboard makes a focusable splitter work from the keyboard, as a window splitter: the
// arrow keys along its axis resize by 10px (50px with Shift), Home goes to the minimum and End to
// the maximum, or to the size of the containing block when there is none. The size is reported
// through the same callback as a drag, once the key is let go, so a held key does not send a
// report per repeat. The splitter's aria-valuenow, aria-valuemin and aria-valuemax follow in px.

const KEY_STEP = 10;
const KEY_LARGE_STEP = 50;

export function makeResizable(dotNetRef, element, splitter, options) {
	if (!element || !splitter) return;
	if (splitter._mokaResize) return;

	const opts = options || {};
	const direction = opts.direction || 'horizontal'; // 'horizontal' or 'vertical'
	const reverse = opts.reverse || false; // true for right/bottom panels
	const sizesElement = opts.target === 'element';
	const callbackMethod = opts.callbackMethod || 'OnResized';
	const keyboard = opts.keyboard === true;

	const isHorizontal = direction === 'horizontal';
	const templateProp = isHorizontal ? 'gridTemplateColumns' : 'gridTemplateRows';

	const currentSize = () => isHorizontal ? element.offsetWidth : element.offsetHeight;

	// The limits in px. Resolved per resize, not once when attached: rem, % and the viewport units
	// follow the layout. A track's percentage is a share of its grid container.
	function limits() {
		const gridParent = sizesElement ? null : findGridParent(element);
		const percentBasis = gridParent ? boxSize(gridParent, isHorizontal, false) : undefined;
		return {
			gridParent,
			percentBasis,
			minPx: resolveLength(opts.min, element, isHorizontal, percentBasis) ?? 50,
			maxPx: resolveLength(opts.max, element, isHorizontal, percentBasis) ?? Infinity
		};
	}

	// Where End goes: the maximum, or the whole containing block when there is none.
	function endOf({ percentBasis, maxPx }) {
		return Number.isFinite(maxPx) ? maxPx : percentBasis ?? containingBlockSize(element, isHorizontal);
	}

	// What one resize works with, taken when it starts.
	function startResize() {
		const bounds = limits();
		const { gridParent, minPx, maxPx } = bounds;

		// Resolve the dragged track and snapshot the track list once, at the start
		const trackIndex = gridParent ? findTrackIndex(gridParent, element, isHorizontal) : -1;
		const tracks = trackIndex >= 0
			? snapshotTrackList(gridParent, templateProp, trackIndex, isHorizontal)
			: null;

		function apply(size) {
			if (opts.applySize) {
				opts.applySize(size);
			} else if (tracks) {
				// Update the parent grid template directly for correct visual feedback
				gridParent.style[templateProp] = setTrack(tracks, trackIndex, size + 'px').join(' ');
			} else if (isHorizontal) {
				element.style.width = size + 'px';
			} else {
				element.style.height = size + 'px';
			}
		}

		return {
			startSize: currentSize(),
			minPx,
			endPx: () => endOf(bounds),
			// The minimum wins over the maximum, as it does in CSS.
			clamp: size => Math.max(minPx, Math.min(maxPx, size)),
			apply,

			// Keeps the grid template, or the element's size in 'element' mode, until Blazor renders
			// the new size over it: clearing it first flashes the old size while that render is on
			// its way. The 'track' fallback clears the element's size as it always has, because the
			// grid owns a dock panel's size. Returns the size to report, which in 'element' mode is
			// the size the element rendered at.
			settle(size) {
				if (tracks) {
					apply(size);
				} else if (sizesElement) {
					apply(size);
					size = currentSize();
					apply(size);
				} else if (isHorizontal) {
					element.style.width = '';
				} else {
					element.style.height = '';
				}

				syncValues();
				return size;
			}
		};
	}

	function report(size) {
		if (dotNetRef) {
			dotNetRef.invokeMethodAsync(callbackMethod, size);
		}
	}

	function syncValues() {
		if (!keyboard) return;

		const bounds = limits();
		const endPx = endOf(bounds);
		splitter.setAttribute('aria-valuenow', String(Math.round(currentSize())));
		splitter.setAttribute('aria-valuemin', String(Math.round(bounds.minPx)));
		if (Number.isFinite(endPx)) {
			splitter.setAttribute('aria-valuemax', String(Math.round(Math.max(bounds.minPx, endPx))));
		} else {
			splitter.removeAttribute('aria-valuemax');
		}
	}

	function onPointerDown(e) {
		if (e.button !== 0) return;
		e.preventDefault();
		e.stopPropagation();

		const startPos = isHorizontal ? e.clientX : e.clientY;
		const resize = startResize();

		document.body.style.userSelect = 'none';
		document.body.style.cursor = isHorizontal ? 'col-resize' : 'row-resize';

		// Disable iframe pointer events during resize
		const iframes = document.querySelectorAll('iframe');
		iframes.forEach(f => f.style.pointerEvents = 'none');

		function calcNewSize(e) {
			const currentPos = isHorizontal ? e.clientX : e.clientY;
			const delta = reverse ? startPos - currentPos : currentPos - startPos;
			return resize.clamp(resize.startSize + delta);
		}

		let lastSize = resize.startSize;

		function onPointerMove(e) {
			lastSize = calcNewSize(e);
			resize.apply(lastSize);
		}

		// A cancelled pointer (the browser took the touch for a gesture) has no usable position, so
		// the drag ends at the last size it showed. Without it the listeners stayed, and the next
		// mouse move resized with no button held.
		function onPointerUp(e) {
			document.removeEventListener('pointermove', onPointerMove);
			document.removeEventListener('pointerup', onPointerUp);
			document.removeEventListener('pointercancel', onPointerUp);

			document.body.style.userSelect = '';
			document.body.style.cursor = '';
			iframes.forEach(f => f.style.pointerEvents = '');

			report(resize.settle(e.type === 'pointercancel' ? lastSize : calcNewSize(e)));
		}

		document.addEventListener('pointermove', onPointerMove);
		document.addEventListener('pointerup', onPointerUp);
		document.addEventListener('pointercancel', onPointerUp);
	}

	// A size from the keyboard waiting to be reported.
	let keyedSize = null;

	function onKeyDown(e) {
		if (e.altKey || e.ctrlKey || e.metaKey) return;

		const step = e.shiftKey ? KEY_LARGE_STEP : KEY_STEP;
		const grow = reverse ? -step : step;
		const deltas = isHorizontal
			? { ArrowRight: grow, ArrowLeft: -grow }
			: { ArrowDown: grow, ArrowUp: -grow };
		if (!Object.hasOwn(deltas, e.key) && e.key !== 'Home' && e.key !== 'End') return;

		// The arrows and Home and End would scroll the page as well.
		e.preventDefault();

		const resize = startResize();
		const target = e.key === 'Home' ? resize.minPx
			: e.key === 'End' ? resize.endPx()
				: resize.startSize + deltas[e.key];
		if (!Number.isFinite(target)) return;

		keyedSize = resize.settle(resize.clamp(target));
	}

	function reportKeyedSize() {
		if (keyedSize === null) return;

		const size = keyedSize;
		keyedSize = null;
		report(size);
	}

	splitter.addEventListener('pointerdown', onPointerDown);
	if (keyboard) {
		splitter.addEventListener('keydown', onKeyDown);
		splitter.addEventListener('keyup', reportKeyedSize);
		splitter.addEventListener('blur', reportKeyedSize);
		splitter.addEventListener('focus', syncValues);
		syncValues();
	}

	splitter._mokaResize = {
		destroy: () => {
			splitter.removeEventListener('pointerdown', onPointerDown);
			splitter.removeEventListener('keydown', onKeyDown);
			splitter.removeEventListener('keyup', reportKeyedSize);
			splitter.removeEventListener('blur', reportKeyedSize);
			splitter.removeEventListener('focus', syncValues);
			delete splitter._mokaResize;
		}
	};
}

export function removeResizable(splitter) {
	splitter?._mokaResize?.destroy();
}

// Moves the line between two children of a grid whose tracks alternate child, gutter, child, gutter, child. Only
// the two children beside the gutter change size, so a split of three keeps its third child where it was. This is
// what a window splitter does (WAI-ARIA "Window Splitter"): the gutter is a focusable role="separator" whose
// aria-valuenow is the first child's share of the pair, in percent.
//
// options.direction: 'horizontal' moves a line between columns, 'vertical' between rows.
// options.index: the gutter's number, so it sits between child index and child index + 1.
// options.min, options.max: one CSS length or null per child (see resolveLength); a missing min is 48px.
// options.flex: one flag per child, true when its track is a share (fr) rather than a length. A share is written back
//   as fr weights in proportion to the sizes, so the split keeps its proportions when its container resizes.
// The callback gets every child's size in px, once per gesture: on release, or on keyup for the keyboard.

const SPLIT_MIN = 48;

export function makeSplitter(dotNetRef, container, gutter, options) {
	if (!container || !gutter || gutter._mokaSplitter) return;

	const opts = options || {};
	const callbackMethod = opts.callbackMethod || 'OnSplitterMoved';
	const report = sizes => dotNetRef?.invokeMethodAsync(callbackMethod, sizes);
	let keyed = null;

	const onPointerDown = e => startSplitterDrag(container, gutter, e, opts, report);
	const onKeyDown = e => {
		const sizes = keySplitter(container, gutter, e, opts);
		if (sizes) keyed = sizes;
	};
	const onKeyUp = () => {
		if (keyed) {
			report(keyed);
			keyed = null;
		}
	};
	const onFocus = () => syncSplitterValues(container, gutter, opts);

	gutter.addEventListener('pointerdown', onPointerDown);
	gutter.addEventListener('keydown', onKeyDown);
	gutter.addEventListener('keyup', onKeyUp);
	gutter.addEventListener('blur', onKeyUp);
	gutter.addEventListener('focus', onFocus);
	syncSplitterValues(container, gutter, opts);

	gutter._mokaSplitter = {
		destroy: () => {
			gutter.removeEventListener('pointerdown', onPointerDown);
			gutter.removeEventListener('keydown', onKeyDown);
			gutter.removeEventListener('keyup', onKeyUp);
			gutter.removeEventListener('blur', onKeyUp);
			gutter.removeEventListener('focus', onFocus);
			delete gutter._mokaSplitter;
		}
	};
}

export function removeSplitter(gutter) {
	gutter?._mokaSplitter?.destroy();
}

// Starts a pointer drag of the gutter, for a caller that listens for pointerdown itself (one delegated listener for
// many gutters). done(sizes) runs once, on release, with every child's size in px; not at all for a press that never
// moved.
export function startSplitterDrag(container, gutter, e, options, done) {
	if (e.button !== 0) return false;
	const horizontal = (options.direction || 'horizontal') === 'horizontal';
	const pair = measurePair(container, horizontal, options);
	if (!pair) return false;

	e.preventDefault();
	e.stopPropagation();

	const start = horizontal ? e.clientX : e.clientY;
	let sizes = null;

	document.body.style.userSelect = 'none';
	document.body.style.cursor = horizontal ? 'col-resize' : 'row-resize';
	const iframes = document.querySelectorAll('iframe');
	iframes.forEach(f => f.style.pointerEvents = 'none');
	gutter.setAttribute('data-moka-dragging', '');

	function onMove(ev) {
		const delta = (horizontal ? ev.clientX : ev.clientY) - start;
		sizes = applyPair(container, gutter, pair, pair.a + delta);
	}

	function onUp() {
		document.removeEventListener('pointermove', onMove);
		document.removeEventListener('pointerup', onUp);
		document.removeEventListener('pointercancel', onUp);
		document.body.style.userSelect = '';
		document.body.style.cursor = '';
		iframes.forEach(f => f.style.pointerEvents = '');
		gutter.removeAttribute('data-moka-dragging');
		if (sizes) done?.(sizes);
	}

	document.addEventListener('pointermove', onMove);
	document.addEventListener('pointerup', onUp);
	document.addEventListener('pointercancel', onUp);
	return true;
}

// Moves the gutter for a key press: the arrows along its axis by 10px (50px with Shift), Home to the first child's
// minimum, End to its maximum. Returns every child's new size in px, or null when the key isn't one of those. The
// caller reports once the key is let go, so a held key doesn't send a report per repeat.
export function keySplitter(container, gutter, e, options) {
	if (e.altKey || e.ctrlKey || e.metaKey) return null;
	const horizontal = (options.direction || 'horizontal') === 'horizontal';
	const step = e.shiftKey ? KEY_LARGE_STEP : KEY_STEP;
	const deltas = horizontal ? { ArrowRight: step, ArrowLeft: -step } : { ArrowDown: step, ArrowUp: -step };
	if (!Object.hasOwn(deltas, e.key) && e.key !== 'Home' && e.key !== 'End') return null;

	e.preventDefault();
	const pair = measurePair(container, horizontal, options);
	if (!pair) return null;

	const target = e.key === 'Home' ? -Infinity
		: e.key === 'End' ? Infinity
			: pair.a + deltas[e.key];
	return applyPair(container, gutter, pair, target);
}

// Writes aria-valuenow, aria-valuemin and aria-valuemax on the gutter from the sizes on screen.
export function syncSplitterValues(container, gutter, options) {
	const horizontal = (options.direction || 'horizontal') === 'horizontal';
	const pair = measurePair(container, horizontal, options);
	if (pair) writeSplitterValues(gutter, pair, pair.a);
}

// The child tracks in px, the two either side of the gutter, and their limits. The computed template lists every
// track in px; the inline one keeps the gutters as written (a var() gap), so the gutters come from there.
function measurePair(container, horizontal, options) {
	const prop = horizontal ? 'gridTemplateColumns' : 'gridTemplateRows';
	const computed = (getComputedStyle(container)[prop] || '').trim().split(/\s+/).map(parseFloat);
	if (computed.length < 3 || computed.some(n => !Number.isFinite(n))) return null;

	const index = options.index ?? 0;
	const children = computed.filter((_, i) => i % 2 === 0);
	if (index < 0 || index + 1 >= children.length) return null;

	const inline = parseTrackList(container.style[prop]);
	const sameShape = inline && inline.length === computed.length;
	const gutters = [];
	for (let i = 1; i < computed.length; i += 2) gutters.push(sameShape ? inline[i] : computed[i] + 'px');

	const basis = horizontal ? container.clientWidth : container.clientHeight;
	const limit = (list, i, fallback) => resolveLength(list?.[i] ?? null, container, horizontal, basis) ?? fallback;

	return {
		prop,
		children,
		gutters,
		index,
		a: children[index],
		b: children[index + 1],
		minA: limit(options.min, index, SPLIT_MIN),
		minB: limit(options.min, index + 1, SPLIT_MIN),
		maxA: limit(options.max, index, Infinity),
		maxB: limit(options.max, index + 1, Infinity),
		flex: options.flex || []
	};
}

// The first child at size, clamped by both children's limits (the minimum wins, as in CSS), the second taking the
// rest of the pair. Writes the template and the gutter's values, and returns every child's size.
function applyPair(container, gutter, pair, size) {
	const total = pair.a + pair.b;
	let a = Math.min(pair.maxA, Math.max(pair.minA, size));
	let b = Math.min(pair.maxB, Math.max(pair.minB, total - a));
	a = Math.max(pair.minA, total - b);
	b = total - a;

	const sizes = pair.children.slice();
	sizes[pair.index] = a;
	sizes[pair.index + 1] = b;

	const flexSizes = sizes.filter((_, i) => pair.flex[i]);
	const average = flexSizes.length ? flexSizes.reduce((sum, n) => sum + n, 0) / flexSizes.length : 1;
	const tracks = [];
	sizes.forEach((px, i) => {
		if (i > 0) tracks.push(pair.gutters[i - 1]);
		tracks.push(pair.flex[i] ? roundSize(px / (average || 1)) + 'fr' : roundSize(px) + 'px');
	});
	container.style[pair.prop] = tracks.join(' ');
	writeSplitterValues(gutter, pair, a);
	return sizes.map(roundSize);
}

function writeSplitterValues(gutter, pair, a) {
	const total = pair.a + pair.b;
	if (!(total > 0)) return;
	const percent = n => String(Math.round(Math.max(0, Math.min(100, n / total * 100))));
	gutter.setAttribute('aria-valuenow', percent(a));
	gutter.setAttribute('aria-valuemin', percent(Math.max(pair.minA, total - pair.maxB)));
	gutter.setAttribute('aria-valuemax', percent(Math.min(pair.maxA, total - pair.minB)));
}

function roundSize(n) {
	return Math.round(n * 10000) / 10000;
}

// ─── GRID TRACKS ────────────────────────────────────────────
// makeResizable rewrites one track of the grid template while a splitter moves. A track list
// cannot be split on whitespace: minmax(), min(), calc(), fit-content() and repeat() contain
// spaces, and so do line-name groups like [main start].

// The grid that lays the element out: its parent, looking through display: contents wrappers.
// A grid further up only lays out an ancestor, so resizing one of its tracks would size
// something else.
function findGridParent(element) {
	const parent = layoutParent(element);
	if (!parent) return null;
	const display = getComputedStyle(parent).display;
	return display === 'grid' || display === 'inline-grid' ? parent : null;
}

function layoutParent(element) {
	let parent = element.parentElement;
	while (parent && getComputedStyle(parent).display === 'contents') parent = parent.parentElement;
	return parent;
}

// The dragged element's track: an explicit line number, or the named area it sits in.
function findTrackIndex(gridParent, element, isHorizontal) {
	const cs = getComputedStyle(element);
	const raw = isHorizontal ? cs.gridColumnStart : cs.gridRowStart;
	const line = parseInt(raw, 10);
	if (!isNaN(line)) return line - 1;

	const rows = parseAreaRows(getComputedStyle(gridParent).gridTemplateAreas);
	// The dock layout's left and right areas span every row, so the first row is enough.
	if (isHorizontal) return rows[0]?.indexOf(raw) ?? -1;
	return rows.findIndex(row => row.includes(raw));
}

// The track list the drag rewrites, or null when the track cannot be located and the drag
// should size the element instead. The inline template is what Blazor rendered, so it keeps
// flexible tracks like 1fr. The computed one lists every track in pixels, and is the fallback
// when there is no inline template or it cannot say where the track is.
function snapshotTrackList(gridParent, prop, trackIndex, isHorizontal) {
	const inline = parseTrackList(gridParent.style[prop]);
	if (inline && findTrackToken(inline, trackIndex)) return inline;

	const computed = parseTrackList(getComputedStyle(gridParent)[prop]);
	if (!computed || !findTrackToken(computed, trackIndex)) return null;

	// Give the dock layout's content track back its 1fr, so the rest of the layout still flexes.
	const rows = parseAreaRows(getComputedStyle(gridParent).gridTemplateAreas);
	const contentIndex = isHorizontal
		? rows[0]?.indexOf('content') ?? -1
		: rows.findIndex(row => row.includes('content'));
	const restored = contentIndex >= 0 ? setTrack(computed, contentIndex, '1fr') : null;
	return restored ?? computed;
}

// Splits a track list at top-level whitespace. A line-name group is always a token of its own,
// and a parenthesis that closes back to the top level ends the token, as the CSS tokenizer would.
function splitTrackList(value) {
	const tokens = [];
	let token = '';
	let depth = 0;
	let inNames = false;

	for (const ch of String(value ?? '')) {
		if (inNames) {
			token += ch;
			if (ch === ']') {
				inNames = false;
				tokens.push(token);
				token = '';
			}
		} else if (depth === 0 && ch === '[') {
			if (token) tokens.push(token);
			token = ch;
			inNames = true;
		} else if (depth === 0 && /\s/.test(ch)) {
			if (token) tokens.push(token);
			token = '';
		} else {
			token += ch;
			if (ch === '(') {
				depth++;
			} else if (ch === ')' && depth > 0) {
				depth--;
				if (depth === 0) {
					tokens.push(token);
					token = '';
				}
			}
		}
	}

	if (token) tokens.push(token);
	return tokens;
}

// A grid-template-columns/-rows value as tokens, or null when it has no track list of its own.
function parseTrackList(value) {
	const tokens = splitTrackList(value);
	if (tokens.length === 0) return null;
	const first = tokens[0].toLowerCase();
	return ['none', 'subgrid', 'masonry', 'inherit', 'initial', 'unset', 'revert', 'revert-layer']
		.includes(first) ? null : tokens;
}

// repeat(<count>, <tracks>) as { count, tokens }. count is null when layout decides it
// (auto-fill, auto-fit) or the text does not say (var()).
function parseRepeat(token) {
	const match = /^repeat\(([\s\S]*)\)$/i.exec(token);
	if (!match) return null;

	const args = match[1];
	let depth = 0;
	for (let i = 0; i < args.length; i++) {
		const ch = args[i];
		if (ch === '(') {
			depth++;
		} else if (ch === ')') {
			depth--;
		} else if (ch === ',' && depth === 0) {
			const count = args.slice(0, i).trim();
			return {
				count: /^\d+$/.test(count) ? parseInt(count, 10) : null,
				tokens: splitTrackList(args.slice(i + 1))
			};
		}
	}
	return { count: null, tokens: [] };
}

// How many tracks a token stands for, or null when only layout can tell. A top-level var() can
// hold any number of tracks.
function trackCount(token) {
	if (token.startsWith('[')) return 0;

	const repeat = parseRepeat(token);
	if (!repeat) return /^var\(/i.test(token) ? null : 1;
	if (repeat.count === null) return null;

	let perRepeat = 0;
	for (const inner of repeat.tokens) {
		const count = trackCount(inner);
		if (count === null) return null;
		perRepeat += count;
	}
	return repeat.count * perRepeat;
}

// Finds the token holding track `index`, and the track's offset inside it when that token is a
// repeat(). Null when the index is past the list, or a token before it has no fixed count.
function findTrackToken(tokens, index) {
	let first = 0;
	for (let at = 0; at < tokens.length; at++) {
		const count = trackCount(tokens[at]);
		if (count === null) return null;
		if (index < first + count) return { at, offset: index - first };
		first += count;
	}
	return null;
}

// The track list with track `index` set to `size` and every other track as it was written, or
// null when the track cannot be located.
function setTrack(tokens, index, size) {
	const found = findTrackToken(tokens, index);
	if (!found) return null;

	const repeat = parseRepeat(tokens[found.at]);
	if (!repeat) {
		const updated = tokens.slice();
		updated[found.at] = size;
		return updated;
	}

	// The track sits inside repeat(). Write that repeat() out in full so only this copy changes.
	const expanded = [];
	for (let i = 0; i < repeat.count; i++) expanded.push(...repeat.tokens);
	const inner = setTrack(expanded, found.offset, size);
	return inner && mergeLineNames([...tokens.slice(0, found.at), ...inner, ...tokens.slice(found.at + 1)]);
}

// Two line-name groups side by side are invalid, and writing out a repeat() can produce them:
// repeat(2, [a] 1fr [b]) is [a] 1fr [b a] 1fr [b].
function mergeLineNames(tokens) {
	const merged = [];
	for (const token of tokens) {
		const last = merged[merged.length - 1];
		if (token.startsWith('[') && last?.startsWith('[')) {
			const names = `${last.slice(1, -1)} ${token.slice(1, -1)}`.split(/\s+/).filter(Boolean);
			merged[merged.length - 1] = `[${names.join(' ')}]`;
		} else {
			merged.push(token);
		}
	}
	return merged;
}

// grid-template-areas as rows of cells. Inside a row string, a run of dots is one empty cell and
// anything else between whitespace or dots is a named cell, so "a.b" is three cells.
function parseAreaRows(value) {
	const rows = [];
	const strings = /"([^"]*)"|'([^']*)'/g;
	let match;
	while ((match = strings.exec(String(value ?? ''))) !== null) {
		rows.push((match[1] ?? match[2]).match(/\.+|[^\s.]+/g) ?? []);
	}
	return rows;
}

// ─── SORTABLE ──────────────────────────────────────────────
// Drag-to-reorder items within a single container.

export function initSortable(dotNetRef, container, options) {
	if (!container || container._mokaSortable) return;

	const opts = options || {};
	const horizontal = opts.horizontal || false;
	const useDragHandle = opts.dragHandle || false;
	const itemSelector = opts.itemSelector || ':scope > .moka-sortable-item';
	const callbackMethod = opts.callbackMethod || 'OnSortEnd';

	function getItems() {
		return Array.from(container.querySelectorAll(itemSelector))
			.filter(el => !el.classList.contains('moka-sortable-placeholder'));
	}

	function getInsertIndex(e) {
		const items = getItems();
		for (let i = 0; i < items.length; i++) {
			const rect = items[i].getBoundingClientRect();
			const mid = horizontal ? rect.left + rect.width / 2 : rect.top + rect.height / 2;
			const pos = horizontal ? e.clientX : e.clientY;
			if (pos < mid) return i;
		}
		return items.length;
	}

	function onPointerDown(e) {
		const item = e.target.closest(itemSelector.replace(':scope > ', ''));
		if (!item || item.dataset.disabled === 'true' || !container.contains(item)) return;
		if (useDragHandle && !e.target.closest('.moka-sortable-handle')) return;

		e.preventDefault();

		const items = getItems();
		const startIndex = items.indexOf(item);
		if (startIndex < 0) return;

		const rect = item.getBoundingClientRect();
		const offsetX = e.clientX - rect.left;
		const offsetY = e.clientY - rect.top;

		// Create ghost
		const ghost = item.cloneNode(true);
		ghost.className = 'moka-sortable-ghost';
		ghost.style.cssText = `position:fixed;left:${rect.left}px;top:${rect.top}px;width:${rect.width}px;height:${rect.height}px;z-index:99999;pointer-events:none;margin:0;`;
		document.body.appendChild(ghost);

		// Create placeholder
		const placeholder = document.createElement('div');
		placeholder.className = 'moka-sortable-placeholder';
		placeholder.style.cssText = `width:${rect.width}px;height:${rect.height}px;`;
		item.after(placeholder);
		item.style.display = 'none';

		document.body.style.userSelect = 'none';

		function onPointerMove(e) {
			ghost.style.left = (e.clientX - offsetX) + 'px';
			ghost.style.top = (e.clientY - offsetY) + 'px';

			const newIndex = getInsertIndex(e);
			const currentItems = getItems();
			if (newIndex >= currentItems.length) {
				container.appendChild(placeholder);
			} else {
				container.insertBefore(placeholder, currentItems[newIndex]);
			}
		}

		function onPointerUp(e) {
			document.removeEventListener('pointermove', onPointerMove);
			document.removeEventListener('pointerup', onPointerUp);
			document.body.style.userSelect = '';

			// Restore item
			item.style.display = '';
			placeholder.replaceWith(item);
			ghost.remove();

			const finalItems = getItems();
			const finalIndex = finalItems.indexOf(item);

			if (finalIndex !== startIndex && finalIndex >= 0) {
				dotNetRef.invokeMethodAsync(callbackMethod, startIndex, finalIndex);
			}
		}

		document.addEventListener('pointermove', onPointerMove);
		document.addEventListener('pointerup', onPointerUp);
	}

	container.addEventListener('pointerdown', onPointerDown);
	container._mokaSortable = {
		destroy: () => {
			container.removeEventListener('pointerdown', onPointerDown);
			delete container._mokaSortable;
		}
	};
}

export function removeSortable(container) {
	container?._mokaSortable?.destroy();
}

// ─── CANVAS DRAW ────────────────────────────────────────────
// Pointer-based drawing on a canvas element.
// Used for signature pads, annotation tools, etc.
//
// The buffer follows the canvas's displayed size in device pixels and the context is scaled to CSS
// pixels. A buffer of a fixed size is stretched to fit by the browser, which blurred every stroke on a
// high density screen and on a canvas shown wider than its buffer. Resizing the buffer clears it, so
// the canvas is always painted whole from what it holds: a background, an image under the strokes and
// the strokes as points.
//
// Points are in frame units, the CSS pixels of the area the drawing covers. While the canvas is blank
// the frame takes its size. Once something is drawn the frame stays, so a canvas that narrows shows
// the whole drawing smaller instead of cutting it off, and full size again when it widens.

// The export has two pixels per CSS pixel of the frame on every screen: the same image and line weight
// wherever it was drawn, sharp at the canvas's size on screens up to twice the density, and drawn back
// pixel for pixel when a canvas of the same size shows it again.
const CANVAS_EXPORT_SCALE = 2;

function canvasSurface(canvas) {
	canvas._mokaCanvas ??= createCanvasSurface(canvas);
	return canvas._mokaCanvas;
}

function createCanvasSurface(canvas) {
	const ctx = canvas.getContext('2d');
	const surface = {
		background: '#ffffff',
		strokeColor: '#000000',
		strokeWidth: 2,
		paths: [],
		current: null,
		image: null,
		frame: null,
		scale: 1,
		render,
		toFrame,
		endStroke,
		setImage,
		undo,
		toDataUrl,
		destroy
	};

	let cssWidth = 0;
	let cssHeight = 0;
	let ratioQuery = null;

	function watchRatio() {
		ratioQuery = matchMedia(`(resolution: ${window.devicePixelRatio}dppx)`);
		ratioQuery.addEventListener('change', onRatioChange, { once: true });
	}

	function onRatioChange() {
		watchRatio();
		fit(cssWidth, cssHeight);
	}

	function fit(width, height, pixelWidth, pixelHeight) {
		// A hidden canvas measures 0 and keeps the size it had.
		if (!(width >= 1 && height >= 1)) return;

		const ratio = window.devicePixelRatio || 1;
		cssWidth = width;
		cssHeight = height;
		const bufferWidth = pixelWidth || Math.round(width * ratio);
		const bufferHeight = pixelHeight || Math.round(height * ratio);
		if (canvas.width !== bufferWidth) canvas.width = bufferWidth;
		if (canvas.height !== bufferHeight) canvas.height = bufferHeight;

		syncFrame();
		render();
	}

	function isBlank() {
		return surface.paths.length === 0 && !surface.current && !surface.image;
	}

	function syncFrame() {
		if (cssWidth < 1) return;
		if (!surface.frame || isBlank()) surface.frame = { width: cssWidth, height: cssHeight };
		placeImage();
		surface.scale = Math.min(1, cssWidth / surface.frame.width, cssHeight / surface.frame.height);
	}

	// Fit inside the frame and keep the aspect ratio, so a signature from a pad of another shape is not
	// stretched. An SVG without a size of its own reports 0 and fills the frame. Placed once, so the
	// strokes drawn over it stay where they were drawn.
	function placeImage() {
		const image = surface.image;
		if (!image || image.box || !surface.frame) return;

		const { width, height } = surface.frame;
		const imageWidth = image.source.naturalWidth || width;
		const imageHeight = image.source.naturalHeight || height;
		const scale = Math.min(width / imageWidth, height / imageHeight);
		image.box = {
			x: (width - imageWidth * scale) / 2,
			y: (height - imageHeight * scale) / 2,
			width: imageWidth * scale,
			height: imageHeight * scale
		};
	}

	function render() {
		const scaleX = cssWidth >= 1 ? canvas.width / cssWidth * surface.scale : 1;
		const scaleY = cssHeight >= 1 ? canvas.height / cssHeight * surface.scale : 1;
		paint(ctx, scaleX, scaleY);
	}

	function paint(target, scaleX, scaleY) {
		const { width, height } = target.canvas;
		target.setTransform(1, 0, 0, 1, 0, 0);
		target.clearRect(0, 0, width, height);
		target.fillStyle = surface.background;
		target.fillRect(0, 0, width, height);
		target.setTransform(scaleX, 0, 0, scaleY, 0, 0);

		const box = surface.image?.box;
		if (box) {
			target.imageSmoothingQuality = 'high';
			target.drawImage(surface.image.source, box.x, box.y, box.width, box.height);
		}

		target.strokeStyle = surface.strokeColor;
		target.fillStyle = surface.strokeColor;
		target.lineWidth = surface.strokeWidth;
		target.lineCap = 'round';
		target.lineJoin = 'round';
		for (const points of surface.paths) strokePoints(target, points);
		if (surface.current) strokePoints(target, surface.current);
	}

	// The bounding box is in viewport pixels, which a transform on an ancestor scales; the canvas's
	// own size is not.
	function toFrame(e) {
		const rect = canvas.getBoundingClientRect();
		return {
			x: (e.clientX - rect.left) * (cssWidth / rect.width) / surface.scale,
			y: (e.clientY - rect.top) * (cssHeight / rect.height) / surface.scale
		};
	}

	function endStroke() {
		const points = surface.current;
		surface.current = null;
		if (!points?.length) return false;

		surface.paths.push(points);
		growFrame(points);
		render();
		return true;
	}

	// A stroke past the frame, on a canvas that grew after the drawing started, widens the frame to
	// keep it, as far as the canvas shows. That never changes the scale.
	function growFrame(points) {
		const frame = surface.frame;
		if (!frame) return;

		const reach = surface.strokeWidth / 2;
		const shownWidth = cssWidth / surface.scale;
		const shownHeight = cssHeight / surface.scale;
		for (const { x, y } of points) {
			frame.width = Math.max(frame.width, Math.min(x + reach, shownWidth));
			frame.height = Math.max(frame.height, Math.min(y + reach, shownHeight));
		}
	}

	function setImage(source, background) {
		if (background) surface.background = background;
		surface.paths = [];
		surface.current = null;
		surface.image = source ? { source } : null;
		surface.frame = null;
		syncFrame();
		render();
	}

	function undo(strokeColor, strokeWidth, background) {
		if (surface.paths.length === 0) return false;

		if (strokeColor) surface.strokeColor = strokeColor;
		if (strokeWidth) surface.strokeWidth = strokeWidth;
		if (background) surface.background = background;
		surface.paths.pop();
		syncFrame();
		render();
		return true;
	}

	function toDataUrl() {
		const frame = surface.frame ?? { width: canvas.width, height: canvas.height };
		const output = document.createElement('canvas');
		output.width = Math.max(1, Math.round(frame.width * CANVAS_EXPORT_SCALE));
		output.height = Math.max(1, Math.round(frame.height * CANVAS_EXPORT_SCALE));
		paint(output.getContext('2d'), output.width / frame.width, output.height / frame.height);
		return output.toDataURL('image/png');
	}

	function destroy() {
		observer.disconnect();
		ratioQuery?.removeEventListener('change', onRatioChange);
		if (canvas._mokaCanvas === surface) delete canvas._mokaCanvas;
	}

	const observer = new ResizeObserver(entries => {
		// Taking the canvas off the page reports a size too, and the resolution query would otherwise
		// keep a removed canvas alive.
		if (!canvas.isConnected) {
			destroy();
			return;
		}

		const entry = entries[entries.length - 1];
		const css = entry.contentBoxSize?.[0];
		const pixels = entry.devicePixelContentBoxSize?.[0];
		fit(css?.inlineSize ?? canvas.clientWidth, css?.blockSize ?? canvas.clientHeight,
			pixels?.inlineSize, pixels?.blockSize);
	});

	// device-pixel-content-box gives the exact device pixels the canvas covers, so a ratio such as 1.25
	// lines the buffer up with the screen, and it reports a new ratio (zoom, another monitor) as well.
	// Safari throws on it, and gets CSS pixels and a resolution query instead.
	try {
		observer.observe(canvas, { box: 'device-pixel-content-box' });
	} catch {
		observer.observe(canvas);
		watchRatio();
	}

	fit(canvas.clientWidth, canvas.clientHeight);
	return surface;
}

// Midpoints joined by curves through the points between them, so a stroke is smooth rather than a run of
// straight segments. A tap is a dot: the canvas leaves out a line of no length, round caps and all.
function strokePoints(ctx, points) {
	const [first] = points;
	ctx.beginPath();
	if (points.every(point => point.x === first.x && point.y === first.y)) {
		ctx.arc(first.x, first.y, ctx.lineWidth / 2, 0, Math.PI * 2);
		ctx.fill();
		return;
	}

	ctx.moveTo(first.x, first.y);
	for (let i = 1; i < points.length - 1; i++) {
		const point = points[i];
		const next = points[i + 1];
		ctx.quadraticCurveTo(point.x, point.y, (point.x + next.x) / 2, (point.y + next.y) / 2);
	}

	const last = points[points.length - 1];
	ctx.lineTo(last.x, last.y);
	ctx.stroke();
}

// Sizes the buffer to the canvas's displayed size in device pixels, and keeps it so while the canvas
// resizes or the pixel ratio changes. Drawing and the other canvas calls do it too, if this didn't.
export function fitCanvas(canvas, options) {
	if (!canvas) return;

	const surface = canvasSurface(canvas);
	if (options?.backgroundColor) surface.background = options.backgroundColor;
	surface.render();
}

export function initCanvasDraw(dotNetRef, canvas, options) {
	if (!canvas) return;
	if (canvas._mokaCanvasDraw) return;

	const surface = canvasSurface(canvas);
	const opts = options || {};
	if (opts.strokeColor) surface.strokeColor = opts.strokeColor;
	if (opts.strokeWidth) surface.strokeWidth = opts.strokeWidth;
	if (opts.backgroundColor) surface.background = opts.backgroundColor;
	surface.render();

	let pointerId = null;
	let frameRequest = 0;

	// Blazor Server closes the connection over a message above 32 KB, and a signature passes that after a
	// dozen strokes, so the drawing goes as a stream, which travels in chunks.
	function reportDrawing() {
		if (surface.paths.length === 0) {
			dotNetRef.invokeMethodAsync('OnSignatureChanged', null);
			return;
		}

		const bytes = new TextEncoder().encode(surface.toDataUrl());
		dotNetRef.invokeMethodAsync('OnSignatureStream', DotNet.createJSStreamReference(bytes));
	}

	function onPointerDown(e) {
		if (pointerId !== null) return;
		e.preventDefault();
		pointerId = e.pointerId;
		surface.current = [surface.toFrame(e)];
		surface.render();
	}

	// A fast stroke brings several coalesced points to one event. The canvas is painted whole once a
	// frame: stroking the growing path again on every move piled up its anti-aliased edge into a
	// jagged one.
	function onPointerMove(e) {
		if (e.pointerId !== pointerId || !surface.current) return;
		e.preventDefault();

		const coalesced = e.getCoalescedEvents?.() ?? [];
		for (const event of coalesced.length > 0 ? coalesced : [e]) {
			surface.current.push(surface.toFrame(event));
		}

		frameRequest ||= requestAnimationFrame(() => {
			frameRequest = 0;
			surface.render();
		});
	}

	function onPointerUp(e) {
		if (e.pointerId !== pointerId) return;
		pointerId = null;
		cancelAnimationFrame(frameRequest);
		frameRequest = 0;
		if (surface.endStroke()) reportDrawing();
	}

	canvas.addEventListener('pointerdown', onPointerDown);
	canvas.addEventListener('pointermove', onPointerMove);
	canvas.addEventListener('pointerup', onPointerUp);
	canvas.addEventListener('pointerleave', onPointerUp);

	canvas._mokaCanvasDraw = {
		undo: (strokeColor, strokeWidth, bgColor) => {
			if (surface.undo(strokeColor, strokeWidth, bgColor)) reportDrawing();
		},
		destroy: () => {
			cancelAnimationFrame(frameRequest);
			canvas.removeEventListener('pointerdown', onPointerDown);
			canvas.removeEventListener('pointermove', onPointerMove);
			canvas.removeEventListener('pointerup', onPointerUp);
			canvas.removeEventListener('pointerleave', onPointerUp);
			delete canvas._mokaCanvasDraw;
		}
	};
}

// Forgets the strokes and the image and paints the background. Works on a canvas drawing was never
// attached to.
export function clearCanvas(canvas, bgColor) {
	if (canvas) canvasSurface(canvas).setImage(null, bgColor);
}

// Replaces the drawing with an image, fitted into the canvas and centred. Strokes drawn after it go
// over it, and undoing them leaves it.
export function setCanvasImage(canvas, image, bgColor) {
	if (canvas) canvasSurface(canvas).setImage(image, bgColor);
}

export function undoCanvas(canvas, strokeColor, strokeWidth, bgColor) {
	canvas?._mokaCanvasDraw?.undo(strokeColor, strokeWidth, bgColor);
}

export function getCanvasDataUrl(canvas) {
	return canvas?._mokaCanvas?.toDataUrl() ?? null;
}

export function isCanvasEmpty(canvas) {
	return (canvas?._mokaCanvas?.paths.length ?? 0) === 0;
}

// Detaches drawing and stops following the canvas's size.
export function removeCanvasDraw(canvas) {
	canvas?._mokaCanvasDraw?.destroy();
	canvas?._mokaCanvas?.destroy();
}

// ─── POINTER ────────────────────────────────────────────────

// For a drag .NET handles itself. By the time the call gets here on Blazor Server the pointer may
// already be released, and setPointerCapture throws for a pointer that's gone.
export function capturePointer(element, pointerId) {
	try {
		element?.setPointerCapture(pointerId);
	} catch {
	}
}

// ─── SCROLL ─────────────────────────────────────────────────
// Utility scroll functions used by multiple components.

export function scrollToBottom(element) {
	if (element) element.scrollTop = element.scrollHeight;
}

export function scrollIntoView(element) {
	element?.scrollIntoView({ behavior: 'smooth', block: 'nearest', inline: 'nearest' });
}

// ─── COLOR ─────────────────────────────────────────────────
// Utilities for color picker: eyedropper, gradient area drag, slider drag.

export function isEyeDropperSupported() {
	return 'EyeDropper' in window;
}

export async function pickColor() {
	if (!window.EyeDropper) return null;
	try {
		const dropper = new EyeDropper();
		const result = await dropper.open();
		return result.sRGBHex;
	} catch { return null; }
}

export function initColorArea(dotNetRef, element, callbackMethod) {
	if (!element) return;
	if (element._mokaColorArea) return;

	function getPosition(e) {
		const rect = element.getBoundingClientRect();
		const x = Math.max(0, Math.min(1, (e.clientX - rect.left) / rect.width));
		const y = Math.max(0, Math.min(1, (e.clientY - rect.top) / rect.height));
		return { x, y };
	}

	function onPointerDown(e) {
		e.preventDefault();
		element.setPointerCapture(e.pointerId);
		const { x, y } = getPosition(e);
		dotNetRef.invokeMethodAsync(callbackMethod || 'OnColorAreaChanged', x, y);
	}

	function onPointerMove(e) {
		if (!element.hasPointerCapture(e.pointerId)) return;
		const { x, y } = getPosition(e);
		dotNetRef.invokeMethodAsync(callbackMethod || 'OnColorAreaChanged', x, y);
	}

	function onPointerUp(e) {
		if (element.hasPointerCapture(e.pointerId)) {
			element.releasePointerCapture(e.pointerId);
		}
	}

	element.addEventListener('pointerdown', onPointerDown);
	element.addEventListener('pointermove', onPointerMove);
	element.addEventListener('pointerup', onPointerUp);

	element._mokaColorArea = {
		destroy: () => {
			element.removeEventListener('pointerdown', onPointerDown);
			element.removeEventListener('pointermove', onPointerMove);
			element.removeEventListener('pointerup', onPointerUp);
			delete element._mokaColorArea;
		}
	};
}

export function removeColorArea(element) {
	element?._mokaColorArea?.destroy();
}

export function initColorSlider(dotNetRef, element, callbackMethod) {
	if (!element) return;
	if (element._mokaColorSlider) return;

	function getPosition(e) {
		const rect = element.getBoundingClientRect();
		return Math.max(0, Math.min(1, (e.clientX - rect.left) / rect.width));
	}

	function onPointerDown(e) {
		e.preventDefault();
		element.setPointerCapture(e.pointerId);
		const x = getPosition(e);
		dotNetRef.invokeMethodAsync(callbackMethod || 'OnHueSliderChanged', x);
	}

	function onPointerMove(e) {
		if (!element.hasPointerCapture(e.pointerId)) return;
		const x = getPosition(e);
		dotNetRef.invokeMethodAsync(callbackMethod || 'OnHueSliderChanged', x);
	}

	function onPointerUp(e) {
		if (element.hasPointerCapture(e.pointerId)) {
			element.releasePointerCapture(e.pointerId);
		}
	}

	element.addEventListener('pointerdown', onPointerDown);
	element.addEventListener('pointermove', onPointerMove);
	element.addEventListener('pointerup', onPointerUp);

	element._mokaColorSlider = {
		destroy: () => {
			element.removeEventListener('pointerdown', onPointerDown);
			element.removeEventListener('pointermove', onPointerMove);
			element.removeEventListener('pointerup', onPointerUp);
			delete element._mokaColorSlider;
		}
	};
}

export function removeColorSlider(element) {
	element?._mokaColorSlider?.destroy();
}

// ─── LENGTHS ────────────────────────────────────────────────
// Resize limits arrive from .NET as CSS lengths such as "240px", "12rem", "30%" or "50vh".

/**
 * Resolves a CSS length to pixels along one axis.
 * A number or a bare numeric string counts as pixels, and 0 is a length like any other.
 * rem follows the root font size and em the element's own. % is a share of percentBasis when
 * given, otherwise of the element's containing block. vw, vh, vmin, vmax and their d/s/l
 * variants follow the viewport.
 * @returns {number|null} Null when the value is empty or uses syntax this does not read, such as
 *   calc(), min() or var().
 */
export function resolveLength(value, element, horizontal, percentBasis) {
	if (typeof value === 'number') return Number.isFinite(value) ? value : null;
	if (typeof value !== 'string') return null;

	const match = /^\s*([+-]?(?:\d+\.?\d*|\.\d+)(?:e[+-]?\d+)?)\s*([a-z%]*)\s*$/i.exec(value);
	if (!match) return null;

	const amount = parseFloat(match[1]);
	const unit = match[2].toLowerCase();

	if (unit === '' || unit === 'px') return amount;
	if (unit === 'rem') return amount * fontSize(document.documentElement);
	if (unit === 'em') return amount * fontSize(element ?? document.documentElement);
	if (unit === '%') {
		const basis = percentBasis ?? containingBlockSize(element, horizontal);
		return basis === null ? null : amount * basis / 100;
	}

	const viewport = /^[dls]?v(w|h|min|max)$/.exec(unit);
	if (!viewport) return null;
	const width = window.innerWidth;
	const height = window.innerHeight;
	const size = viewport[1] === 'w' ? width
		: viewport[1] === 'h' ? height
			: viewport[1] === 'min' ? Math.min(width, height)
				: Math.max(width, height);
	return amount * size / 100;
}

function fontSize(element) {
	return parseFloat(getComputedStyle(element).fontSize) || 16;
}

// What a percentage width or height on the element resolves against: the viewport inside its
// scrollbars for a fixed element, the padding box of the positioned ancestor for an absolute one, the grid area for a
// grid item, and the parent's content box otherwise.
function containingBlockSize(element, horizontal) {
	if (!element) return null;

	const position = getComputedStyle(element).position;
	if (position === 'fixed') return horizontal ? document.documentElement.clientWidth : document.documentElement.clientHeight;

	const absolute = position === 'absolute';
	const block = (absolute ? element.offsetParent : layoutParent(element)) ?? document.documentElement;
	if (!absolute && findGridParent(element)) return gridAreaSize(element, horizontal);
	return boxSize(block, horizontal, absolute);
}

// A grid item's percentages resolve against its grid area, not the grid container, and no DOM API
// reports the area. So CSS resolves 100% on the element itself for a moment, with the element's
// own limits lifted. Nothing paints in between, so the change is never seen.
function gridAreaSize(element, horizontal) {
	const [size, min, max] = horizontal ? ['width', 'minWidth', 'maxWidth'] : ['height', 'minHeight', 'maxHeight'];
	const style = element.style;
	const saved = [style[size], style[min], style[max]];

	style[size] = '100%';
	style[min] = '0px';
	style[max] = 'none';
	const area = parseFloat(getComputedStyle(element)[size]);
	[style[size], style[min], style[max]] = saved;

	return Number.isFinite(area) ? area : null;
}

// The content box, or the padding box when includePadding is set. clientWidth leaves out the
// border and any scrollbar, as a containing block does.
function boxSize(element, horizontal, includePadding) {
	const size = horizontal ? element.clientWidth : element.clientHeight;
	if (includePadding) return size;

	const cs = getComputedStyle(element);
	const padding = horizontal
		? parseFloat(cs.paddingLeft) + parseFloat(cs.paddingRight)
		: parseFloat(cs.paddingTop) + parseFloat(cs.paddingBottom);
	return size - (padding || 0);
}
