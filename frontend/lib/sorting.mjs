const textComparer = new Intl.Collator('ru', {
  numeric: true,
  sensitivity: 'base',
});

export function sortRecords(records, selectedFields, getValue, direction = 'ascending') {
  if (selectedFields.length === 0) {
    return records;
  }

  const directionMultiplier = direction === 'descending' ? -1 : 1;

  return records
    .map((record, index) => ({ record, index }))
    .sort((first, second) => {
      for (const field of selectedFields) {
        const firstValue = getValue(first.record, field);
        const secondValue = getValue(second.record, field);
        const firstIsEmpty = firstValue === null || firstValue === undefined || firstValue === '';
        const secondIsEmpty = secondValue === null || secondValue === undefined || secondValue === '';

        if (firstIsEmpty !== secondIsEmpty) {
          return firstIsEmpty ? 1 : -1;
        }

        if (firstIsEmpty) {
          continue;
        }

        let comparison;
        if (typeof firstValue === 'number' && typeof secondValue === 'number') {
          comparison = firstValue - secondValue;
        } else {
          comparison = textComparer.compare(String(firstValue), String(secondValue));
        }

        if (comparison !== 0) {
          return comparison * directionMultiplier;
        }
      }

      return first.index - second.index;
    })
    .map(item => item.record);
}
