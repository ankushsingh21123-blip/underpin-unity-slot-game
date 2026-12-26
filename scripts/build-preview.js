// Bundle only the two browser files for GitHub Pages.
const fs = require('node:fs');
const path = require('node:path');
const root = path.resolve(__dirname, '..');
const read = file => fs.readFileSync(path.join(root, 'web', file), 'utf8');
const tag = '<script src="slot-logic.js"></script>';
const page = read('index.html');
if (!page.includes(tag)) throw new Error('Missing slot-logic script');
const html = page.replace(tag, () => '<script>\n' + read('slot-logic.js') + '\n</script>');
fs.mkdirSync(path.join(root, 'docs'), { recursive: true });
fs.writeFileSync(path.join(root, 'docs/index.html'), html);
