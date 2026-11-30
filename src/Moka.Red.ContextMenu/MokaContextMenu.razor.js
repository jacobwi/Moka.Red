/**
 * MokaContextMenu JS module - measurement and viewport clamping for context menus.
 *
 * Menus are position: fixed, so every coordinate here is in viewport space. The viewport they can use is the root's
 * client box: the window's inner size counts the page's scrollbars, and a menu clamped to it ends under one.
 */

// Shared with other packages; the relative import resolves against this module's own URL.
export { preventKeys } from '../Moka.Red.Core/moka-keys.js';
export { trackHover } from '../Moka.Red.Core/moka-hover.js';
export { openTab } from '../Moka.Red.Core/moka-links.js';

const DEFAULT_MARGIN = 8;

/** Elements that had focus when a menu opened, keyed by an opaque token. */
const focusStash = new Map();
let focusTokenSeed = 0;

/**
 * Measures a menu element and the viewport it lives in.
 * @param {HTMLElement} element - The menu root element.
 * @returns {{left:number, top:number, width:number, height:number, viewportWidth:number, viewportHeight:number}|null}
 */
export function measureMenu(element) {
    if (!element) return null;

    const rect = element.getBoundingClientRect();
    return {
        left: rect.left,
        top: rect.top,
        width: rect.width,
        height: rect.height,
        viewportWidth: document.documentElement.clientWidth,
        viewportHeight: document.documentElement.clientHeight
    };
}

/**
 * Measures the item a sub-menu hangs off, together with its parent menu's edges.
 * @param {HTMLElement} menuElement - The parent menu root element.
 * @param {number} index - The value of the item's data-moka-ctx-index attribute.
 * @returns {{menuLeft:number, menuRight:number, itemTop:number}|null}
 */
export function measureItemAnchor(menuElement, index) {
    if (!menuElement) return null;

    const menuRect = menuElement.getBoundingClientRect();
    // :scope keeps the lookup on this menu's own rows - an open sub-menu is a DOM child
    // and reuses the same index attribute.
    const item = menuElement.querySelector(`:scope > [data-moka-ctx-index="${index}"]`);
    const itemRect = item ? item.getBoundingClientRect() : null;

    return {
        menuLeft: menuRect.left,
        menuRight: menuRect.right,
        itemTop: itemRect ? itemRect.top : menuRect.top
    };
}

/**
 * Clamps a menu box into the viewport.
 * @param {number} x - Desired left coordinate.
 * @param {number} y - Desired top coordinate.
 * @param {number} width - Measured menu width.
 * @param {number} height - Measured menu height.
 * @param {number} [margin] - Gap kept between the menu and the viewport edge.
 * @returns {{x:number, y:number}}
 */
export function constrainToViewport(x, y, width, height, margin) {
    const gap = typeof margin === "number" ? margin : DEFAULT_MARGIN;
    const maxX = Math.max(gap, document.documentElement.clientWidth - width - gap);
    const maxY = Math.max(gap, document.documentElement.clientHeight - height - gap);

    return {
        x: Math.min(Math.max(x, gap), maxX),
        y: Math.min(Math.max(y, gap), maxY)
    };
}

/**
 * Measures the element that currently has focus, for a menu the keyboard opened. A keyboard click
 * and the context-menu key both report a position of 0,0, so the menu has nothing to open under
 * unless it asks where focus is. Called while positioning, before the menu takes focus itself.
 * @returns {{left:number, top:number, bottom:number}|null} Null when nothing useful has focus.
 */
export function measureFocusedElement() {
    const active = document.activeElement;
    if (!active || active === document.body || active === document.documentElement) {
        return null;
    }

    const rect = active.getBoundingClientRect();
    // A focused element with no box (display: contents, or detached) anchors nothing.
    if (rect.width === 0 && rect.height === 0) {
        return null;
    }

    return { left: rect.left, top: rect.top, bottom: rect.bottom };
}

/**
 * Remembers the currently focused element so it can be restored when the menu closes.
 * @returns {string|null} A token for restoreFocus, or null when nothing useful had focus.
 */
export function captureFocus() {
    const active = document.activeElement;
    if (!active || active === document.body || typeof active.focus !== "function") {
        return null;
    }

    const token = `moka-ctx-${++focusTokenSeed}`;
    focusStash.set(token, active);
    return token;
}

/**
 * Restores focus to the element captured under the given token and drops the token.
 * @param {string} token - A token returned by captureFocus.
 */
export function restoreFocus(token) {
    if (!token) return;

    const element = focusStash.get(token);
    focusStash.delete(token);

    // Only while focus is still in a menu or nowhere. The menu closes before the item's action
    // runs, and that action may already have put focus somewhere that matters, like a dialog.
    const active = document.activeElement;
    const focusIsLoose = !active || active === document.body || !!active.closest('.moka-ctx-menu, .moka-radial-menu');
    if (element && element.isConnected && focusIsLoose) {
        element.focus();
    }
}

/**
 * Focuses a menu after one of its submenus closed, when focus was in that submenu. Removing the
 * focused element leaves focus on the body, which is how that case shows. A hover can close a
 * submenu the keyboard is using, and without this the keys would go nowhere.
 * @param {HTMLElement} menuElement - The menu that stays open.
 */
export function reclaimFocus(menuElement) {
    if (!menuElement || !menuElement.isConnected) return;

    const active = document.activeElement;
    if (!active || active === document.body) {
        menuElement.focus();
    }
}
