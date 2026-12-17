export function parseCsv(text) {
  text = text.replace(/^\uFEFF/, '');
  let quoted = false, commas = 0, semicolons = 0;
  for (let i = 0; i < text.length; i++) {
    const c = text[i];
    if (c === '"') { if (quoted && text[i + 1] === '"') i++; else quoted = !quoted; }
    else if (!quoted && (c === '\n' || c === '\r')) break;
    else if (!quoted && c === ',') commas++;
    else if (!quoted && c === ';') semicolons++;
  }
  const separator = semicolons > commas ? ';' : ',';
  const rows = []; let row = [], cell = '', inQuotes = false, closed = false;
  for (let i = 0; i < text.length; i++) {
    const c = text[i];
    if (inQuotes) {
      if (c === '"' && text[i + 1] === '"') { cell += '"'; i++; }
      else if (c === '"') { inQuotes = false; closed = true; }
      else cell += c;
    } else if (c === '"' && cell === '' && !closed) inQuotes = true;
    else if (c === separator) { row.push(cell); cell = ''; closed = false; }
    else if (c === '\n' || c === '\r') { row.push(cell); rows.push(row); row = []; cell = ''; closed = false; if (c === '\r' && text[i + 1] === '\n') i++; }
    else if (closed || c === '"') throw new Error('Некорректные кавычки в CSV.');
    else cell += c;
  }
  if (inQuotes) throw new Error('Незакрытые кавычки в CSV.');
  if (cell !== '' || row.length || closed) { row.push(cell); rows.push(row); }
  const nonempty = rows.filter(r => r.some(value => value.trim()));
  if (nonempty.length < 2) throw new Error('CSV должен содержать заголовок и хотя бы одну строку данных.');
  const headers = nonempty[0].map(h => h.trim().toLowerCase());
  if (new Set(headers).size !== headers.length || headers.some(h => !h)) throw new Error('Заголовки CSV должны быть заполнены и уникальны.');
  return nonempty.slice(1).map((values, index) => {
    if (values.length !== headers.length) throw new Error(`Строка данных ${index + 1}: неверное число столбцов.`);
    return Object.fromEntries(headers.map((key, i) => [key, values[i].trim()]));
  });
}

export function prepareRows(text, section) {
  return parseCsv(text).map((row, index) => {
    if (!row.name) throw new Error(`Строка данных ${index + 1}: заполните Name.`);
    return section === 'companies' ? { name: row.name, address: row.address || null, phoneNumber: row.phonenumber || null, email: row.email || null, domain: row.domain || null } : { name: row.name };
  });
}
