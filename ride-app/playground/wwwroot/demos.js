// Every demo is one tab. To add one: make a folder next to this file, then add a line here.
const demos = [
  { path: '/nearby-drivers/', name: '1. Nearby drivers' },
  { path: '/choosing-the-driver/', name: '2. Choosing the driver' },
];

const style = document.createElement('style');
style.textContent = `
.tabs { display: flex; gap: 4px; align-items: center; overflow-x: auto; background: #081215; border-bottom: 1px solid #26434a; padding: 0 14px; font: 15px/1 "Segoe UI", system-ui, sans-serif; white-space: nowrap }
.tabs a, .tabs span { color: #a9bfc3; text-decoration: none; padding: 15px 12px; border-bottom: 3px solid transparent }
.tabs a:hover { color: #fff } .tabs a:focus-visible { outline: 3px solid #fff; outline-offset: -3px }
.tabs a[aria-current] { color: #fff; font-weight: 600; border-color: #2fd4c6 }
.tabs .brand { color: #2fd4c6; font-weight: 600; padding-left: 8px } .tabs span { opacity: .7 }`;
document.head.append(style);

const nav = document.createElement('nav');
nav.className = 'tabs';
nav.setAttribute('aria-label', 'Demos');
const add = (tag, text, attributes = {}) => {
  const e = Object.assign(document.createElement(tag), { textContent: text });
  for (const [name, value] of Object.entries(attributes)) e.setAttribute(name, value);
  nav.append(e);
};
add('a', 'The Tech Sketch', { class: 'brand', href: 'https://youtube.com/@thetechsketch' });
for (const d of demos) add('a', d.name, { href: d.path, ...(location.pathname.startsWith(d.path) && { 'aria-current': 'page' }) });
add('span', 'More coming soon');
document.body.prepend(nav);
const current = nav.querySelector('[aria-current]');
if (current) nav.scrollLeft = current.offsetLeft - 40; // on a phone, keep the current tab in view
