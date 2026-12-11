'use client';

export default function SortingControls({ fields, selectedFields, onToggleField, direction, onChangeDirection }) {
  return (
    <div className="sorting-controls" aria-label="Настройки сортировки">
      <div className="sorting-description">
        <strong>Сортировка</strong>
        <span>Выберите поля по порядку приоритета. Повторное нажатие снимает выбор.</span>
      </div>

      <div className="sorting-fields">
        {fields.map(field => {
          const priority = selectedFields.indexOf(field.key);
          const isSelected = priority !== -1;

          return (
            <button
              type="button"
              key={field.key}
              className={`sorting-field ${isSelected ? 'sorting-field-selected' : ''}`}
              aria-pressed={isSelected}
              onClick={() => onToggleField(field.key)}
            >
              {field.label}
              {isSelected && <span className="sorting-priority">{priority + 1}</span>}
            </button>
          );
        })}
      </div>

      <label className="sorting-direction">
        Направление
        <select value={direction} onChange={event => onChangeDirection(event.target.value)}>
          <option value="ascending">По возрастанию</option>
          <option value="descending">По убыванию</option>
        </select>
      </label>
    </div>
  );
}
