'use client';

import { useState } from 'react';
import { Upload, X } from 'lucide-react';

const template = 'DeviceType,DeviceModel,Manufacturer,OperatingSystem,Status,Company,Hostname,IPAddress,DomainName,Percent\nServer,PowerEdge,Dell,Linux,Active,Company X,server-01,192.168.1.10,example.local,12.5\n';

export default function DeviceImport({ token, onClose, onImported }) {
  const [file, setFile] = useState(null);
  const [uploading, setUploading] = useState(false);
  const [error, setError] = useState('');

  async function submit(event) {
    event.preventDefault();
    if (!file || !file.name.toLowerCase().endsWith('.csv')) {
      setError('Выберите файл с расширением .csv.');
      return;
    }
    setError('');
    setUploading(true);
    try {
      const form = new FormData();
      form.append('file', file);
      const response = await fetch('/api/v1/devices/import', {
        method: 'POST',
        headers: { Authorization: `Bearer ${token}` },
        body: form
      });
      if (!response.ok) {
        const message = await response.text();
        throw new Error(message || `Ошибка сервера: ${response.status}`);
      }
      const result = await response.json();
      await onImported(result.importedCount);
    } catch (error) {
      setError(error.message || 'Не удалось загрузить файл. Проверьте подключение.');
    } finally {
      setUploading(false);
    }
  }

  return <div className="modal-overlay" onClick={() => !uploading && onClose()}>
    <div className="modal" role="dialog" aria-modal="true" aria-labelledby="import-title" onClick={event => event.stopPropagation()}>
      <div className="modal-head">
        <div><div className="section-kicker">ИМПОРТ УСТРОЙСТВ</div><h2 id="import-title">Загрузка CSV</h2><p>Добавьте устройства из файла в формате CSV.</p></div>
        <button className="icon-button" onClick={onClose} disabled={uploading} aria-label="Закрыть"><X size={19}/></button>
      </div>
      <form onSubmit={submit}>
        <div className="import-help">
          <strong>Как подготовить файл</strong>
          <p>Используйте кодировку UTF-8 и запятую или точку с запятой в качестве разделителя. Первая строка — заголовки столбцов.</p>
          <p>Модель и производитель заполняются вместе или остаются пустыми. Новые компании и другие значения справочников будут созданы автоматически.</p>
          <p>Каждая строка добавляет новое устройство, даже если оно уже существует.</p>
          <a href={`data:text/csv;charset=utf-8,${encodeURIComponent(template)}`} download="devices-template.csv">Скачать пример CSV</a>
        </div>
        <label className="form-field import-file"><span>CSV-файл</span><input type="file" accept=".csv,text/csv" required disabled={uploading} onChange={event => { setFile(event.target.files?.[0] || null); setError(''); }}/></label>
        {error && <div className="form-error" role="alert">{error}</div>}
        <div className="modal-actions"><button type="button" className="secondary-button" disabled={uploading} onClick={onClose}>Отмена</button><button className="primary-button" disabled={uploading || !file}><Upload size={17}/>{uploading ? 'Загрузка...' : 'Импортировать'}</button></div>
      </form>
    </div>
  </div>;
}
