// Moves a MokaSortable's items with a pointer, through moka-drag.js, or with the keyboard. From the keyboard Blazor's
// elements never move: the item stays in place, raised, and a bar marks where it would land. Only the drop reaches .NET,
// which moves the item in its list and draws the list again.

import { initSortable, removeSortable } from '../../Moka.Red.Core/moka-drag.js';

const lists = new WeakMap();

const BAR = 3;

export function bindSortable(root, dotnet, options) {
	if (!root || lists.has(root)) return;

	const opts = options ?? {};
	const horizontal = !!opts.horizontal;
	initSortable(dotnet, root, { horizontal, dragHandle: !!opts.dragHandle });

	let picked = null;

	const items = () => [...root.querySelectorAll(':scope > .moka-sortable-item')];
	const itemOf = el => {
		const item = el?.closest?.('.moka-sortable-item');
		return item && item.parentElement === root ? item : null;
	};

	// The list may own only its items, so what a screen reader hears lives outside it, beside the theme's root.
	const status = document.createElement('div');
	status.setAttribute('role', 'status');
	status.className = 'moka-visually-hidden';
	const marker = document.createElement('div');
	marker.setAttribute('aria-hidden', 'true');
	marker.className = 'moka-sortable-marker';
	Object.assign(marker.style, {
		position: 'fixed', zIndex: 'var(--moka-z-popover)', pointerEvents: 'none', display: 'none',
		background: 'var(--moka-color-primary)', borderRadius: 'var(--moka-radius-full)',
	});
	const host = root.closest('.moka-root') ?? document.body;
	host.append(status, marker);

	const announce = message => {
		if (!message) return;
		status.textContent = '';
		requestAnimationFrame(() => { status.textContent = message; });
	};

	const words = (template, item, index) => (template ?? '')
		.replaceAll('{item}', nameOf(item))
		.replaceAll('{position}', String(index + 1))
		.replaceAll('{count}', String(items().length));

	// Where the item would land among the others: a bar across the gap before the item it would go in front of, or
	// after the last one.
	const show = (item, index) => {
		const others = items().filter(other => other !== item);
		if (others.length === 0) return;
		const style = getComputedStyle(root);
		const rtl = style.direction === 'rtl';
		const gap = (parseFloat(horizontal ? style.columnGap : style.rowGap) || 0) / 2;
		const last = index >= others.length;
		const box = others[last ? others.length - 1 : index].getBoundingClientRect();
		if (horizontal) {
			const x = last === rtl ? box.left - gap : box.right + gap;
			Object.assign(marker.style, {
				display: 'block', left: `${x - BAR / 2}px`, top: `${box.top}px`, width: `${BAR}px`, height: `${box.height}px`,
			});
		} else {
			const y = last ? box.bottom + gap : box.top - gap;
			Object.assign(marker.style, {
				display: 'block', left: `${box.left}px`, top: `${y - BAR / 2}px`, width: `${box.width}px`, height: `${BAR}px`,
			});
		}
	};

	const hide = () => {
		marker.style.display = 'none';
	};

	const release = () => {
		const p = picked;
		picked = null;
		p.item.removeAttribute('data-moka-picked');
		hide();
		return p;
	};

	// Space picks the focused item up, the arrows and Home and End move where it would land, Space or Enter drops it and
	// Escape or Tab puts it back. Keys pressed on a control inside an item are the control's.
	const onKey = e => {
		const item = itemOf(e.target);
		if (!item || e.target !== item || e.altKey || e.ctrlKey || e.metaKey) return;

		if (!picked) {
			if (e.key !== ' ' || item.dataset.disabled === 'true') return;
			e.preventDefault();
			const index = items().indexOf(item);
			picked = { item, from: index, index };
			item.setAttribute('data-moka-picked', '');
			announce(words(opts.pickedUp, item, index));
			return;
		}

		if (item !== picked.item) return;
		const room = items().length - 1;
		const rtl = horizontal && getComputedStyle(root).direction === 'rtl';
		const earlier = horizontal ? (rtl ? 'ArrowRight' : 'ArrowLeft') : 'ArrowUp';
		const later = horizontal ? (rtl ? 'ArrowLeft' : 'ArrowRight') : 'ArrowDown';
		let { index } = picked;
		switch (e.key) {
			case earlier: index = Math.max(0, index - 1); break;
			case later: index = Math.min(room, index + 1); break;
			case 'Home': index = 0; break;
			case 'End': index = room; break;
			case ' ':
			case 'Enter': {
				e.preventDefault();
				const p = release();
				announce(words(opts.dropped, p.item, p.index));
				if (p.index !== p.from) {
					dotnet.invokeMethodAsync('Move', p.from, p.index, true).catch(() => { });
				}
				return;
			}
			case 'Escape': {
				e.preventDefault();
				e.stopPropagation();
				const p = release();
				announce(words(opts.cancelled, p.item, p.from));
				return;
			}
			case 'Tab': {
				const p = release();
				announce(words(opts.cancelled, p.item, p.from));
				return;
			}
			default: return;
		}
		e.preventDefault();
		if (index === picked.index) return;
		picked.index = index;
		if (index === picked.from) {
			hide();
		} else {
			show(picked.item, index);
			const others = items().filter(other => other !== picked.item);
			others[Math.min(index, others.length - 1)]?.scrollIntoView({ block: 'nearest', inline: 'nearest' });
		}
		announce(words(opts.moving, picked.item, index));
	};

	const onBlur = e => {
		if (picked && e.target === picked.item) {
			const p = release();
			announce(words(opts.cancelled, p.item, p.from));
		}
	};

	root.addEventListener('keydown', onKey);
	root.addEventListener('focusout', onBlur);
	lists.set(root, {
		dispose() {
			if (picked) release();
			removeSortable(root);
			root.removeEventListener('keydown', onKey);
			root.removeEventListener('focusout', onBlur);
			marker.remove();
			status.remove();
		},
	});
}

export function unbindSortable(root) {
	lists.get(root)?.dispose();
	lists.delete(root);
}

// After an item moves from the keyboard, focus follows it to its new place.
export function focusItem(root, index) {
	root?.querySelector(`:scope > .moka-sortable-item[data-index="${index}"]`)?.focus();
}

function nameOf(item) {
	const named = item.getAttribute('aria-label');
	if (named) return named;
	const text = (item.textContent ?? '').replace(/\s+/g, ' ').trim();
	return text.length > 80 ? `${text.slice(0, 79)}…` : text;
}
