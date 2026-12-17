'use client';

import { useState } from 'react';
import { Upload, X } from 'lucide-react';
import { prepareRows } from '../lib/csv-import.mjs';

const configs = {
  devices: { title: 'устройств', template: 'DeviceType,DeviceModel,Manufacturer,OperatingSystem,Status,Company,Hostname,IPAddress,DomainName,Percent\nServer,PowerEdge,Dell,Linux,Active,Company X,server-01,192.168.1.10,example.local,12.5\n', help: 'Модель и производитель заполняются вместе или остаются пустыми. Новые значения справочников создаются автоматически.' },
  companies: { title: 'компаний', template: 'Name,Address,PhoneNumber,Email,Domain\nCompany X,Москва,+70000000000,info@example.com,example.com\n', local: true },
  employees: { title: 'сотрудников', template: 'Company,LastName,FirstName,MiddleName,Email,PhoneNumber,CompanyDomain\nCompany X,Иванов,Иван,Иванович,ivan@example.com,+70000000000,example.com\n', help: 'Компания определяется по названию и создаётся при необходимости. Отчество и домен компании необязательны.' },
  locations: { title: 'расположений', template: 'Company,LocationName,LocationAddress,CompanyDomain\nCompany X,Офис,Москва,example.com\n', help: 'Компания определяется по названию и создаётся при необходимости. Домен компании необязателен.' },
  software: { title: 'программного обеспечения', template: 'Software\n"[{""name"":""Example"",""version"":""1.0""}]"\n', help: 'Столбец Software содержит JSON-массив объектов с полями name и необязательным version. Кавычки внутри CSV удваиваются.' },
  manufacturers: { title: 'производителей', template: 'Manufacturer\nDell\n' },
  types: { title: 'типов устройств', template: 'DeviceType\nServer\n' },
  statuses: { title: 'статусов', template: 'Name\nActive\n', local: true },
  'operating-systems': { title: 'операционных систем', template: 'OperatingSystem,OperatingSystemVersion,OperatingSystemArchitecture,OperatingSystemCore\nLinux,1,x64,core\n' },
  models: { title: 'моделей', template: 'DeviceModel,Manufacturer,DeviceType\nPowerEdge,Dell,Server\n', help: 'Модель и производитель заполняются вместе. Тип и производитель создаются при необходимости.' },
};

export default function DeviceImport({ token, section, onClose, onImported, onPartial }) {
  const config = configs[section];
  const [file, setFile] = useState(null);
  const [uploading, setUploading] = useState(false);
  const [error, setError] = useState('');
  async function submit(event) {
    event.preventDefault();
    if (!file || !file.name.toLowerCase().endsWith('.csv')) { setError('Выберите файл с расширением .csv.'); return; }
    setError(''); setUploading(true);
    let imported = 0;
    try {
      if (config.local) {
        const rows = prepareRows(await file.text(), section);
        for (const row of rows) {
          const response = await fetch(`/api/v1/${section}`, { method: 'POST', headers: { Authorization: `Bearer ${token}`, 'Content-Type': 'application/json' }, body: JSON.stringify(row) });
          if (!response.ok) throw new Error(`Ошибка при создании строки ${imported + 1}: ${await response.text() || response.status}`);
          imported++;
        }
      } else {
        const form = new FormData(); form.append('file', file);
        const response = await fetch(`/api/v1/${section}/import`, { method: 'POST', headers: { Authorization: `Bearer ${token}` }, body: form });
        if (!response.ok) throw new Error(await response.text() || `Ошибка сервера: ${response.status}`);
        imported = (await response.json()).importedCount;
      }
      await onImported(imported);
    } catch (error) {
      if (imported) await onPartial();
      setError(`${error.message || 'Не удалось загрузить файл. Проверьте подключение.'}${imported ? ` Уже создано записей: ${imported}. Повторная загрузка может создать дубликаты.` : ''}`);
    } finally { setUploading(false); }
  }
  return <div className="modal-overlay" onClick={() => !uploading && onClose()}><div className="modal" role="dialog" aria-modal="true" aria-labelledby="import-title" onClick={event => event.stopPropagation()}>
    <div className="modal-head"><div><div className="section-kicker">ИМПОРТ {config.title.toUpperCase()}</div><h2 id="import-title">Загрузка CSV</h2><p>Добавьте записи из файла в формате CSV.</p></div><button className="icon-button" onClick={onClose} disabled={uploading} aria-label="Закрыть"><X size={19}/></button></div>
    <form onSubmit={submit}><div className="import-help"><strong>Как подготовить файл</strong><p>Используйте кодировку UTF-8 и запятую или точку с запятой в качестве разделителя. Первая строка — заголовки столбцов из примера.</p>{config.help && <p>{config.help}</p>}{config.local && <p>Обязательно заполните Name. Записи создаются по одной; при ошибке уже созданные записи сохраняются. Повторный импорт может создать дубликаты.</p>}<a href={`data:text/csv;charset=utf-8,${encodeURIComponent(config.template)}`} download={`${section}-template.csv`}>Скачать пример CSV</a></div><label className="form-field import-file"><span>CSV-файл</span><input type="file" accept=".csv,text/csv" required disabled={uploading} onChange={event => { setFile(event.target.files?.[0] || null); setError(''); }}/></label>{error && <div className="form-error" role="alert">{error}</div>}<div className="modal-actions"><button type="button" className="secondary-button" disabled={uploading} onClick={onClose}>Отмена</button><button className="primary-button" disabled={uploading || !file}><Upload size={17}/>{uploading ? 'Загрузка...' : 'Импортировать'}</button></div></form>
  </div></div>;
}
