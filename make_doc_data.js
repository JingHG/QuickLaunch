
const fs = require('fs');

const genContent = fs.readFileSync(require('path').join(__dirname, 'generate_help_html.js'), 'utf8');
const docDataStart = genContent.indexOf('const docData = {');
const docDataEnd = genContent.indexOf('// HTML Template builder', docDataStart);
const jsonLiteral = genContent.slice(docDataStart + 'const docData = '.length, docDataEnd).trim().replace(/;$/, '');

const obj = eval('(' + jsonLiteral + ')');
fs.writeFileSync(require('path').join(__dirname, 'docData.json'), JSON.stringify(obj, null, 2), 'utf8');
console.log("SUCCESS. Languages extracted:", Object.keys(obj).length);
