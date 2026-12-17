'use client';

import { useEffect, useMemo, useState } from 'react';
import DeviceImport from './DeviceImport';
import CompanyDetails from './CompanyDetails';
import DeviceViews, { deviceColumns, DeviceDetails } from './DeviceViews';
import SortingControls from './SortingControls';
import { sortRecords } from '../lib/sorting.mjs';
import { Activity, Archive, ArrowDownUp, ArrowRight, Box, Building2, Check, ChevronDown, ChevronLeft, ChevronRight, CircleHelp, Cpu, Database, HardDrive, Layers3, LayoutDashboard, MapPin, Menu, Monitor, MoreHorizontal, Plus, RefreshCw, Search, Settings2, ShieldCheck, Trash2, Users, X } from 'lucide-react';

const sections = [
  { key: 'devices', label: 'Устройства', icon: Monitor, singular: 'устройство' },
  { key: 'companies', label: 'Компании', icon: Building2, singular: 'компанию' },
  { key: 'employees', label: 'Сотрудники', icon: Users, singular: 'сотрудника' },
  { key: 'locations', label: 'Расположения', icon: MapPin, singular: 'расположение' },
  { key: 'software', label: 'Программное обеспечение', icon: Cpu, singular: 'программное обеспечение' },
  { key: 'manufacturers', label: 'Производители', icon: Box, singular: 'производителя' },
  { key: 'types', label: 'Типы устройств', icon: Layers3, singular: 'тип устройства' },
  { key: 'statuses', label: 'Статусы', icon: Activity, singular: 'статус' },
  { key: 'operating-systems', label: 'Операционные системы', icon: Cpu, singular: 'операционную систему' },
  { key: 'models', label: 'Модели', icon: HardDrive, singular: 'модель' },
];
const fields = {
  devices: [
    { key: 'hostname', label: 'Hostname', placeholder: 'Например, workstation-01' },
    { key: 'serialNumber', label: 'Серийный номер' },
    { key: 'companyId', label: 'Компания', options: 'companies', required: true },
    { key: 'deviceTypeId', label: 'Тип устройства', options: 'types', required: true },
    { key: 'deviceModelId', label: 'Модель', options: 'models' },
    { key: 'operatingSystemId', label: 'Операционная система', options: 'operating-systems', required: true },
    { key: 'statusId', label: 'Статус', options: 'statuses', required: true },
    { key: 'ipAddress', label: 'IP-адрес', placeholder: '192.168.1.10' },
    { key: 'domainName', label: 'Домен', placeholder: 'company.local' },
    { key: 'percent', label: 'Процент', type: 'number', placeholder: '0' },
  ],
  companies: [{ key: 'name', label: 'Название', required: true }, { key: 'address', label: 'Адрес' }, { key: 'phoneNumber', label: 'Телефон' }, { key: 'email', label: 'Email', type: 'email' }, { key: 'domain', label: 'Домен' }],
  employees: [{ key: 'lastName', label: 'Фамилия', required: true }, { key: 'firstName', label: 'Имя', required: true }, { key: 'middleName', label: 'Отчество' }, { key: 'email', label: 'Email', type: 'email', required: true }, { key: 'phoneNumber', label: 'Телефон', required: true }, { key: 'companyId', label: 'Компания', options: 'companies', required: true }],
  locations: [{ key: 'name', label: 'Название', required: true }, { key: 'address', label: 'Адрес', required: true }, { key: 'companyId', label: 'Компания', options: 'companies', required: true }],
  software: [{ key: 'name', label: 'Название', required: true }, { key: 'version', label: 'Версия' }],
  manufacturers: [{ key: 'name', label: 'Название', required: true }],
  types: [{ key: 'name', label: 'Название', required: true }],
  statuses: [{ key: 'name', label: 'Название', required: true }],
  'operating-systems': [{ key: 'name', label: 'Название', required: true }, { key: 'version', label: 'Версия' }, { key: 'architecture', label: 'Архитектура' }, { key: 'core', label: 'Ядро' }],
  models: [{ key: 'name', label: 'Название', required: true }, { key: 'manufacturerId', label: 'Производитель', options: 'manufacturers', required: true }, { key: 'deviceTypeId', label: 'Тип устройства', options: 'types', required: true }],
};

function initials(value) { return (value || '?').split(/[\s.-]+/).filter(Boolean).slice(0, 2).map(part => part[0]).join('').toUpperCase(); }
function lookup(data, key, id) { return data[key]?.find(item => item.id === id)?.name || '—'; }
function PercentBadge({ value }) {
  if (value === null || value === undefined || !Number.isFinite(Number(value))) return '\u2014';
  const hue = Math.max(0, Math.min(100, Number(value))) * 0.9;
  return <span className="percent-badge" style={{ '--percent-hue': hue }}>{value}%</span>;
}
function getError(message) {
  if (message.includes('Entity is in use')) return 'Нельзя удалить запись: она используется в других объектах.';
  if (message.includes('Referenced entity')) return 'Связанная запись не найдена. Обновите данные и попробуйте снова.';
  return message || 'Не удалось выполнить операцию.';
}

export default function Dashboard({ initialResults, token, roles }) {
  const canEdit = roles.includes('admin') || roles.includes('manager');
  const [results, setResults] = useState(initialResults);
  const [active, setActive] = useState('devices');
  const [overview, setOverview] = useState(false);
  const [viewsPage, setViewsPage] = useState(false);
  const [selectedViewId, setSelectedViewId] = useState('');
  const [saveViewOpen, setSaveViewOpen] = useState(false);
  const [deviceSidebarVisible, setDeviceSidebarVisible] = useState(false);
  const isDeviceScreen = active === 'devices' && !overview;
  const [query, setQuery] = useState('');
  const [employeeCompany, setEmployeeCompany] = useState('');
  const [sortFieldsBySection, setSortFieldsBySection] = useState({});
  const [sortDirectionsBySection, setSortDirectionsBySection] = useState({});
  const [editing, setEditing] = useState(null);
  const [importing, setImporting] = useState(false);
  const [deviceFields, setDeviceFields] = useState(['Company', 'DeviceType', 'DeviceModel', 'Status', 'IPAddress', 'Hostname', 'DomainName', 'Location', 'Percent']);
  const [selectedDevice, setSelectedDevice] = useState(null);
  const [selectedCompanyId, setSelectedCompanyId] = useState(null);
  const [saving, setSaving] = useState(false);
  const [notice, setNotice] = useState('');
  const [mobileOpen, setMobileOpen] = useState(false);
  const data = Object.fromEntries(sections.map(section => [section.key, results[section.key]?.data || []]));
  const current = sections.find(section => section.key === active);
  const filtered = useMemo(() => (results[active]?.data || []).filter(item => (active !== 'employees' || !employeeCompany || String(item.companyId) === employeeCompany) && (JSON.stringify(item).toLocaleLowerCase('ru').includes(query.toLocaleLowerCase('ru').trim()) || (active === 'employees' && lookup(data, 'companies', item.companyId).toLocaleLowerCase('ru').includes(query.toLocaleLowerCase('ru').trim())))), [results, active, query, employeeCompany]);
  const selectedSortFields = sortFieldsBySection[active] || [];
  const sortDirection = sortDirectionsBySection[active] || 'ascending';
  const availableSortFields = [{ key: 'id', label: 'ID' }, ...fields[active]];

  function toggleSortField(fieldKey) {
    setSortFieldsBySection(previous => {
      const currentFields = previous[active] || [];
      const nextFields = currentFields.includes(fieldKey)
        ? currentFields.filter(key => key !== fieldKey)
        : [...currentFields, fieldKey];

      return { ...previous, [active]: nextFields };
    });
  }

  function getSortValue(item, fieldKey) {
    const field = fields[active].find(currentField => currentField.key === fieldKey);
    if (field?.options) {
      return data[field.options].find(option => option.id === item[fieldKey])?.name ?? null;
    }
    return item[fieldKey];
  }

  const sortedRecords = sortRecords(filtered, selectedSortFields, getSortValue, sortDirection);
  const total = results.devices?.data.length || 0;
  const filled = (key) => results[key]?.error ? '—' : results[key]?.data.length || 0;

  useEffect(() => {
    refresh();
  }, [token]);

  async function refresh() {
    const entries = await Promise.all(sections.map(async ({ key }) => {
      try {
        const response = await fetch(`/api/v1/${key}`, { cache: 'no-store', headers: { Authorization: `Bearer ${token}` } });
        if (!response.ok) throw new Error();
        return [key, { data: await response.json(), error: null }];
      } catch { return [key, { data: [], error: 'Не удалось загрузить данные. Проверьте подключение к API и базе данных.' }]; }
    }));
    setResults(Object.fromEntries(entries));
  }
  function selectSection(key) { setViewsPage(false); setSelectedViewId(''); setEmployeeCompany(''); if (key === 'devices') setDeviceSidebarVisible(false); setOverview(false); setActive(key); setQuery(''); setNotice(''); setMobileOpen(false); }
  function openEditor(item = null) {
    const values = Object.fromEntries(fields[active].map(field => [field.key, item?.[field.key] ?? (field.key === 'percent' ? 0 : '')]));
    setNotice(''); setEditing({ id: item?.id, values });
  }
  async function save(event) {
    event.preventDefault(); setSaving(true); setNotice('');
    const payload = { ...editing.values };
    fields[active].forEach(field => {
      if (field.options) payload[field.key] = payload[field.key] === '' ? null : Number(payload[field.key]);
      if (field.type === 'number') payload[field.key] = Number(payload[field.key] || 0);
      if (!field.required && !field.options && payload[field.key] === '') payload[field.key] = null;
    });
    if (editing.id) payload.id = editing.id;
    try {
      const response = await fetch(`/api/v1/${active}${editing.id ? `/${editing.id}` : ''}`, { method: editing.id ? 'PUT' : 'POST', headers: { 'Content-Type': 'application/json', Authorization: `Bearer ${token}` }, body: JSON.stringify(payload) });
      if (!response.ok) throw new Error(getError(await response.text()));
      setEditing(null); await refresh(); setNotice('Изменения сохранены.');
    } catch (error) { setNotice(getError(error.message)); }
    finally { setSaving(false); }
  }
  async function remove(item) {
    if (!window.confirm(`Удалить «${item.hostname || item.name || [item.lastName, item.firstName].filter(Boolean).join(' ')}»? Это действие нельзя отменить.`)) return;
    setNotice('');
    try {
      const response = await fetch(`/api/v1/${active}/${item.id}`, { method: 'DELETE', headers: { Authorization: `Bearer ${token}` } });
      if (!response.ok) throw new Error(getError(await response.text()));
      await refresh(); setNotice('Запись удалена.');
    } catch (error) { setNotice(getError(error.message)); }
  }
  const columns = active === 'devices' ? ['Имя устройства', ...deviceFields.map(key => deviceColumns.find(field => field.key === key)?.label || key)] : active === 'locations' ? ['Название', 'Адрес', 'Компания'] : active === 'software' ? ['Название', 'Версия'] : active === 'employees' ? ['Сотрудник', 'Компания', 'Email', 'Телефон'] : active === 'companies' ? ['Компания', 'Адрес', 'Контакты', 'Сотрудники'] : active === 'models' ? ['Модель', 'Производитель', 'Тип устройства'] : ['Название', 'Идентификатор'];

  return <div className="app-shell">
    <aside id="sidebar-navigation" className={`sidebar ${mobileOpen ? 'sidebar-open' : ''} ${isDeviceScreen && !deviceSidebarVisible ? 'sidebar-hidden' : ''}`}>
      <div className="nav-label">ОБЗОР</div>
      <button className={`nav-item overview ${overview ? 'active' : ''}`} onClick={() => { setViewsPage(false); setSelectedViewId(''); setOverview(true); setMobileOpen(false); }}><LayoutDashboard size={18}/> Обзор инфраструктуры</button>
      <nav>{sections.map(section => { const Icon = section.icon; return <div key={section.key}><button className={`nav-item ${!overview && !viewsPage && active === section.key ? 'active' : ''} ${section.key === 'devices' ? 'nav-devices' : ''}`} onClick={() => selectSection(section.key)}><Icon size={18}/><span>{section.label}</span>{section.key === 'devices' && <span className="nav-count">{filled('devices')}</span>}</button>{section.key === 'devices' && <><button className={`nav-item views-nav ${viewsPage ? 'active' : ''}`} onClick={() => { setActive('devices'); setOverview(false); setViewsPage(true); setSelectedViewId(''); setQuery(''); setDeviceSidebarVisible(true); setMobileOpen(false); }}><Layers3 size={18}/><span>Представления</span></button></>}</div>; })}</nav>

    </aside>
    {isDeviceScreen && <button type="button" className={`sidebar-toggle ${deviceSidebarVisible ? 'sidebar-toggle-open' : ''}`} aria-controls="sidebar-navigation" aria-expanded={deviceSidebarVisible} aria-label={deviceSidebarVisible ? '\u0421\u043a\u0440\u044b\u0442\u044c \u0431\u043e\u043a\u043e\u0432\u0443\u044e \u043f\u0430\u043d\u0435\u043b\u044c' : '\u041e\u0442\u043a\u0440\u044b\u0442\u044c \u0431\u043e\u043a\u043e\u0432\u0443\u044e \u043f\u0430\u043d\u0435\u043b\u044c'} onClick={() => { const next = !deviceSidebarVisible; setDeviceSidebarVisible(next); setMobileOpen(next); }}>{deviceSidebarVisible ? <ChevronLeft size={22}/> : <ChevronRight size={22}/>}</button>}
    {mobileOpen && <button className="sidebar-backdrop" aria-label="Закрыть меню" onClick={() => { setMobileOpen(false); setDeviceSidebarVisible(false); }}/> }
    <main className={`main ${isDeviceScreen && !deviceSidebarVisible ? 'main-expanded' : ''} ${isDeviceScreen ? 'device-screen' : ''}`}>
      <header className="topbar"><button className={`mobile-menu icon-button ${isDeviceScreen ? 'device-mobile-menu' : ''}`} aria-label="Открыть меню" onClick={() => setMobileOpen(true)}><Menu size={20}/></button><div className="breadcrumbs"><span>Рабочее пространство</span><span className="crumb-slash">/</span><strong>{overview ? 'Обзор инфраструктуры' : viewsPage ? 'Представления' : current.label}</strong></div><div className="top-actions"><span className="live-dot"/> Система управления активами <div className="top-avatar">А</div></div></header>
      <div className="content">
        <div className="page-heading"><h1>{overview ? 'Обзор инфраструктуры' : viewsPage ? 'Представления' : current.label}<span className="heading-period">.</span></h1>{!overview && !viewsPage && canEdit && <div className="heading-actions"><button className="secondary-button" onClick={() => setImporting(true)}>Импорт CSV</button><button className="primary-button" onClick={() => openEditor()}><Plus size={18}/> Добавить {current.singular}</button></div>}</div>
        {overview && <div className="stats-grid"><Stat icon={Monitor} label="Всего устройств" value={filled('devices')} note="В вашей инфраструктуре" tone="violet"/><Stat icon={Building2} label="Компании" value={filled('companies')} note="В базе данных" tone="blue"/><Stat icon={Layers3} label="Типы устройств" value={filled('types')} note="Категории активов" tone="orange"/><Stat icon={ShieldCheck} label="Статусы" value={filled('statuses')} note="Доступно для назначения" tone="green"/></div>}
        {viewsPage && !overview && <section className="table-card"><DeviceViews token={token} selected={deviceFields} onChange={setDeviceFields} onApply={() => selectSection('devices')} onSelectionChange={setSelectedViewId}/></section>}
        {!overview && (!viewsPage || selectedViewId) && <section className="table-card"><div className="table-heading"><div><div className="section-kicker">КАТАЛОГ АКТИВОВ</div><h2>{active === 'devices' ? (viewsPage ? 'Устройства представления' : 'Все устройства') : current.label} <span className="count-pill">{results[active]?.error ? '—' : filtered.length}</span></h2><p>{active === 'devices' ? 'Просматривайте и управляйте вашими устройствами' : 'Просматривайте и редактируйте записи справочника'}</p></div><button className="icon-button refresh" onClick={refresh} title="Обновить данные" aria-label="Обновить данные"><RefreshCw size={17}/></button></div>
          <div className="table-toolbar"><div className="search"><Search size={17}/><input aria-label="Поиск" placeholder="Поиск по записям..." value={query} onChange={event => setQuery(event.target.value)}/><span>⌘ K</span></div><div className="toolbar-hint"><ArrowDownUp size={15}/> Всего записей: {results[active]?.error ? '—' : (results[active]?.data.length || 0)}</div></div>
          {active === 'employees' && <div className="employee-filter"><label>Компания <select value={employeeCompany} onChange={event => setEmployeeCompany(event.target.value)}><option value="">Все компании</option>{data.companies.map(company => <option key={company.id} value={company.id}>{company.name}</option>)}</select></label></div>}<SortingControls
            fields={availableSortFields}
            selectedFields={selectedSortFields}
            onToggleField={toggleSortField}
            direction={sortDirection}
            onChangeDirection={direction => setSortDirectionsBySection(previous => ({ ...previous, [active]: direction }))}
          />
          {active === 'devices' && <div className="device-column-controls"><details><summary>Поля таблицы ({deviceFields.length})</summary><div className="device-field-list">{deviceColumns.map(column => <label key={column.key}><input type="checkbox" checked={deviceFields.includes(column.key)} onChange={() => setDeviceFields(deviceFields.includes(column.key) ? deviceFields.filter(key => key !== column.key) : [...deviceFields, column.key])}/>{column.label}</label>)}</div><p>Имя устройства показано всегда. Расположение не поддерживается API и не сохраняется в представлении.</p></details><button className="secondary-button" onClick={() => setSaveViewOpen(true)}>Сохранить как представление</button></div>}
          {notice && !editing && <div className="notice" role="status">{notice}<button onClick={() => setNotice('')} aria-label="Закрыть"><X size={16}/></button></div>}
          {results[active]?.error ? <div className="empty"><div className="empty-icon error-icon"><Database size={23}/></div><h3>Нет подключения к данным</h3><p>{results[active].error}</p><button className="secondary-button" onClick={refresh}><RefreshCw size={15}/> Повторить</button></div> : filtered.length === 0 ? <div className="empty"><div className="empty-icon"><Archive size={23}/></div><h3>{query ? 'Ничего не найдено' : 'Здесь пока пусто'}</h3><p>{query ? 'Попробуйте изменить поисковый запрос.' : `Добавьте ${current.singular}, чтобы начать работу.`}</p>{!query && canEdit && <button className="secondary-button" onClick={() => openEditor()}><Plus size={16}/> Добавить запись</button>}</div> : <div className="table-scroll"><table className={active === 'devices' ? 'devices-table' : undefined}><thead><tr>{columns.map((column, index) => <th key={`${column}-${index}`}><span className="column-heading">{column}{active === 'devices' && index > 0 && <button type="button" className="column-remove" aria-label={`Скрыть ${column}`} title={`Скрыть ${column}`} onClick={() => setDeviceFields(previous => previous.filter(key => key !== deviceFields[index - 1]))}><X size={14}/></button>}</span></th>)}<th><span className="sr-only">Действия</span></th></tr></thead><tbody>{sortedRecords.map(item => <tr key={item.id}>
            {active === 'devices' ? <>
              <td data-label="Имя устройства"><div className="identity"><div className="item-icon device-icon"><Monitor size={17}/></div><button type="button" className="device-name-link" onClick={() => setSelectedDevice(item)}>{item.name || item.hostname || `Устройство #${item.id}`}</button></div></td>
              {deviceFields.map(key => <td key={key} data-label={deviceColumns.find(field => field.key === key)?.label}>{key === 'Percent' ? <PercentBadge value={item.percent}/> : deviceColumns.find(field => field.key === key)?.value(item, data) ?? '—'}</td>)}
            </> : active === 'employees' ? <><td><strong>{[item.lastName, item.firstName, item.middleName].filter(Boolean).join(' ')}</strong><small> · ID #{item.id}</small></td><td>{lookup(data, 'companies', item.companyId)}</td><td>{item.email}</td><td>{item.phoneNumber}</td></> : <><td><div className="identity"><div className="item-icon">{initials(item.name)}</div><div>{active === 'companies' ? <button type="button" className="device-name-link" onClick={() => setSelectedCompanyId(item.id)}>{item.name}</button> : <strong>{item.name}</strong>}<small>ID #{item.id}</small></div></div></td>{active === 'companies' ? <><td>{item.address || '—'}</td><td>{item.email || item.phoneNumber || '—'}</td><td><button type="button" className="device-name-link" onClick={() => { selectSection('employees'); setEmployeeCompany(String(item.id)); }}>Сотрудники</button></td></> : active === 'locations' ? <><td>{item.address || '—'}</td><td>{lookup(data, 'companies', item.companyId)}</td></> : active === 'software' ? <td>{item.version || '—'}</td> : active === 'models' ? <><td>{lookup(data, 'manufacturers', item.manufacturerId)}</td><td>{lookup(data, 'types', item.deviceTypeId)}</td></> : <td className="muted">#{item.id}</td>}</>}
            <td className="actions-cell"><div className="row-actions">{canEdit && <><button onClick={() => openEditor(item)} aria-label={`Изменить ${item.hostname || item.name || [item.lastName, item.firstName].filter(Boolean).join(' ')}`} title="Изменить"><Settings2 size={21} strokeWidth={2.4}/></button><button onClick={() => remove(item)} aria-label={`Удалить ${item.hostname || item.name || [item.lastName, item.firstName].filter(Boolean).join(' ')}`} title="Удалить"><Trash2 size={21} strokeWidth={2.4}/></button></>}</div></td></tr>)}</tbody></table></div>}
          <div className="table-footer"><span>Показано {results[active]?.error ? 0 : filtered.length} из {results[active]?.error ? '—' : (results[active]?.data.length || 0)} записей</span></div>
        </section>}
      </div>
    </main>
    {saveViewOpen && <DeviceViews token={token} selected={deviceFields} onChange={setDeviceFields} mode="save" onClose={() => setSaveViewOpen(false)}/>}
    {selectedDevice && selectedCompanyId === null && <DeviceDetails device={selectedDevice} data={data} token={token} onClose={() => setSelectedDevice(null)} onOpenCompany={setSelectedCompanyId}/>}
    {selectedCompanyId !== null && <CompanyDetails companyId={selectedCompanyId} token={token} onClose={() => setSelectedCompanyId(null)}/>}
    {importing && <DeviceImport token={token} section={active} onClose={() => setImporting(false)} onPartial={refresh} onImported={async (count) => {
      setImporting(false);
      await refresh();
      setNotice(`Импортировано записей: ${count}.`);
    }}/>} 
    {editing && <div className="modal-overlay" onClick={() => !saving && setEditing(null)}><div className="modal" role="dialog" aria-modal="true" aria-labelledby="modal-title" onClick={event => event.stopPropagation()}><div className="modal-head"><div><div className="section-kicker">{editing.id ? 'РЕДАКТИРОВАНИЕ' : 'НОВАЯ ЗАПИСЬ'}</div><h2 id="modal-title">{editing.id ? 'Изменить' : 'Добавить'} {current.singular}</h2><p>Заполните данные ниже и сохраните изменения.</p></div><button className="icon-button" onClick={() => setEditing(null)} aria-label="Закрыть"><X size={19}/></button></div><form onSubmit={save}><div className="form-grid">{fields[active].map(field => <label key={field.key} className="form-field"><span>{field.label}{field.required && <b> *</b>}</span>{field.options ? <select required={field.required} value={editing.values[field.key]} onChange={event => setEditing({ ...editing, values: { ...editing.values, [field.key]: event.target.value } })}><option value="">{field.required ? 'Выберите значение' : 'Не выбрано'}</option>{data[field.options].map(option => <option value={option.id} key={option.id}>{option.name}</option>)}</select> : <input required={field.required} type={field.type || 'text'} step={field.type === 'number' ? 'any' : undefined} placeholder={field.placeholder || field.label} value={editing.values[field.key]} onChange={event => setEditing({ ...editing, values: { ...editing.values, [field.key]: event.target.value } })}/>}</label>)}</div>{notice && <div className="form-error" role="alert">{notice}</div>}<div className="modal-actions"><button type="button" className="secondary-button" onClick={() => setEditing(null)}>Отмена</button><button className="primary-button" disabled={saving}><Check size={17}/>{saving ? 'Сохранение...' : 'Сохранить'}</button></div></form></div></div>}
  </div>;
}

function Stat({ icon: Icon, label, value, note, tone }) {
  return <div className="stat-card"><div className="stat-top"><div className={`stat-icon ${tone}`}><Icon size={19}/></div><MoreHorizontal size={17} className="stat-more"/></div><div className="stat-value">{value}</div><div className="stat-label">{label}</div><div className="stat-note"><span className={`note-dot ${tone}`}/>{note}</div></div>;
}
