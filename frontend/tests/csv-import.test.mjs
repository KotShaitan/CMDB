import test from 'node:test';
import assert from 'node:assert/strict';
import { parseCsv, prepareRows } from '../lib/csv-import.mjs';
test('quoted values and semicolon delimiter', () => assert.deepEqual(parseCsv('\ufeffName;Address\r\n"Example; Inc";"line 1\nline ""2"""\r\n'), [{ name: 'Example; Inc', address: 'line 1\nline "2"' }]));
test('validates all rows before import', () => assert.throws(() => prepareRows('Name,Email\nA,a@b\n,none', 'companies')));
test('rejects malformed rows', () => { assert.throws(() => parseCsv('Name,Address\nA')); assert.throws(() => parseCsv('Name\n"broken')); });
test('maps companies and statuses', () => { assert.equal(prepareRows('Name,Domain\nAcme,example.org', 'companies')[0].domain, 'example.org'); assert.deepEqual(prepareRows('Name\nActive', 'statuses'), [{name:'Active'}]); });
