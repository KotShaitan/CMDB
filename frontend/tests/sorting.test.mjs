import test from 'node:test';
import assert from 'node:assert/strict';
import { sortRecords } from '../lib/sorting.mjs';

const records = [
  { id: 1, company: 'Бета', name: 'Устройство 10', percent: 10 },
  { id: 2, company: 'Альфа', name: 'Устройство 2', percent: 2 },
  { id: 3, company: 'Альфа', name: 'Устройство 1', percent: null },
  { id: 4, company: 'Альфа', name: 'Устройство 2', percent: 20 },
];

function getValue(record, field) {
  return record[field];
}

test('несколько полей применяются в порядке выбора', () => {
  const result = sortRecords(records, ['company', 'name'], getValue);
  assert.deepEqual(result.map(record => record.id), [3, 2, 4, 1]);
});

test('числа сортируются численно, пустые значения остаются в конце', () => {
  const ascending = sortRecords(records, ['percent'], getValue);
  const descending = sortRecords(records, ['percent'], getValue, 'descending');
  assert.deepEqual(ascending.map(record => record.id), [2, 1, 4, 3]);
  assert.deepEqual(descending.map(record => record.id), [4, 1, 2, 3]);
});

test('без выбранных полей исходный порядок не меняется', () => {
  const result = sortRecords(records, [], getValue);
  assert.deepEqual(result.map(record => record.id), [1, 2, 3, 4]);
});

test('при равных значениях сохраняется исходный порядок', () => {
  const result = sortRecords(records, ['company', 'name'], getValue);
  assert.ok(result.findIndex(record => record.id === 2) < result.findIndex(record => record.id === 4));
});
