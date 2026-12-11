'use client';

import { useEffect, useMemo, useState } from 'react';
import DeviceImport from './DeviceImport';
import SortingControls from './SortingControls';
import { sortRecords } from '../lib/sorting.mjs';
import { Activity, Archive, ArrowDownUp, ArrowRight, Box, Building2, Check, ChevronDown, CircleHelp, Cpu, Database, HardDrive, Layers3, LayoutDashboard, Menu, Monitor, MoreHorizontal, Plus, RefreshCw, Search, Settings2, ShieldCheck, Trash2, X } from 'lucide-react';

const sections = [
  { key: 'devices', label: 'Устройства', icon: Monitor, singular: 'устройство' },
  { key: 'companies', label: 'Компании', icon: Building2, singular: 'компанию' },
  { key: 'manufacturers', label: 'Производители', icon: Box, singular: 'производителя' },
  { key: 'types', label: 'Типы устройств', icon: Layers3, singular: 'тип устройства' },
  { key: 'statuses', label: 'Статусы', icon: Activity, singular: 'статус' },
  { key: 'operating-systems', label: 'Операционные системы', icon: Cpu, singular: 'операционную систему' },
  { key: 'models', label: 'Модели', icon: HardDrive, singular: 'модель' },
];
const fields = {
  devices: [
    { key: 'hostname', label: 'Имя устройства', placeholder: 'Например, workstation-01', required: true },
    { key: 'companyId', label: 'Компания', options: 'companies', required: true },
    { key: 'deviceTypeId', label: 'Тип устройства', options: 'types', required: true },
    { key: 'deviceModelId', label: 'Модель', options: 'models' },
    { key: 'operatingSystemId', label: 'Операционная система', options: 'operating-systems', required: true },
    { key: 'statusId', label: 'Статус', options: 'statuses', required: true },
    { key: 'ipAddress', label: 'IP-адрес', placeholder: '192.168.1.10', required: true },
    { key: 'domainName', label: 'Домен', placeholder: 'company.local', required: true },
    { key: 'percent', label: 'Процент', type: 'number', placeholder: '0' },
  ],
  companies: [{ key: 'name', label: 'Название', required: true }, { key: 'address', label: 'Адрес' }, { key: 'phoneNumber', label: 'Телефон' }, { key: 'email', label: 'Email', type: 'email' }],
  manufacturers: [{ key: 'name', label: 'Название', required: true }],
  types: [{ key: 'name', label: 'Название', required: true }],
  statuses: [{ key: 'name', label: 'Название', required: true }],
  'operating-systems': [{ key: 'name', label: 'Название', required: true }],
  models: [{ key: 'name', label: 'Название', required: true }, { key: 'manufacturerId', label: 'Производитель', options: 'manufacturers', required: true }, { key: 'deviceTypeId', label: 'Тип устройства', options: 'types', required: true }],
};

function initials(value) { return (value || '?').split(/[\s.-]+/).filter(Boolean).slice(0, 2).map(part => part[0]).join('').toUpperCase(); }
function lookup(data, key, id) { return data[key]?.find(item => item.id === id)?.name || '—'; }
function getError(message) {
  if (message.includes('Entity is in use')) return 'Нельзя удалить запись: она используется в других объектах.';
  if (message.includes('Referenced entity')) return 'Связанная запись не найдена. Обновите данные и попробуйте снова.';
  return message || 'Не удалось выполнить операцию.';
}

export default function Dashboard({ initialResults, token, roles }) {
  const canEdit = roles.includes('admin') || roles.includes('manager');
  const [results, setResults] = useState(initialResults);
  const [active, setActive] = useState('devices');
  const [query, setQuery] = useState('');
  const [sortFieldsBySection, setSortFieldsBySection] = useState({});
  const [sortDirectionsBySection, setSortDirectionsBySection] = useState({});
  const [editing, setEditing] = useState(null);
  const [importing, setImporting] = useState(false);
  const [saving, setSaving] = useState(false);
  const [notice, setNotice] = useState('');
  const [mobileOpen, setMobileOpen] = useState(false);
  const data = Object.fromEntries(sections.map(section => [section.key, results[section.key]?.data || []]));
  const current = sections.find(section => section.key === active);
  const filtered = useMemo(() => (results[active]?.data || []).filter(item => JSON.stringify(item).toLocaleLowerCase('ru').includes(query.toLocaleLowerCase('ru').trim())), [results, active, query]);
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
  function selectSection(key) { setActive(key); setQuery(''); setNotice(''); setMobileOpen(false); }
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
    if (!window.confirm(`Удалить «${item.hostname || item.name}»? Это действие нельзя отменить.`)) return;
    setNotice('');
    try {
      const response = await fetch(`/api/v1/${active}/${item.id}`, { method: 'DELETE', headers: { Authorization: `Bearer ${token}` } });
      if (!response.ok) throw new Error(getError(await response.text()));
      await refresh(); setNotice('Запись удалена.');
    } catch (error) { setNotice(getError(error.message)); }
  }
  const columns = active === 'devices' ? ['Устройство', 'Компания', 'Тип / модель', 'IP-адрес', 'Статус'] : active === 'companies' ? ['Компания', 'Адрес', 'Контакты'] : active === 'models' ? ['Модель', 'Производитель', 'Тип устройства'] : ['Название', 'Идентификатор'];

  return <div className="app-shell">
    <aside className={`sidebar ${mobileOpen ? 'sidebar-open' : ''}`}>
      <div className="brand"><div className="brand-mark"><Layers3 size={20}/></div><div><strong>nexus<span>.</span></strong><small>IT MANAGEMENT</small></div></div>
      <div className="workspace-label">РАБОЧЕЕ ПРОСТРАНСТВО</div>
      <div className="workspace"><div className="workspace-icon">N</div><div><strong>Моя организация</strong><small>Рабочее пространство</small></div><ChevronDown size={15}/></div>
      <div className="nav-label">ОБЗОР</div>
      <button className="nav-item overview" onClick={() => selectSection('devices')}><LayoutDashboard size={18}/> Обзор инфраструктуры</button>
      <div className="nav-label nav-label-flex">УПРАВЛЕНИЕ <span>+</span></div>
      <nav>{sections.map(section => { const Icon = section.icon; return <button key={section.key} className={`nav-item ${active === section.key ? 'active' : ''}`} onClick={() => selectSection(section.key)}><Icon size={18}/><span>{section.label}</span>{section.key === 'devices' && <span className="nav-count">{filled('devices')}</span>}</button>; })}</nav>
      <div className="sidebar-bottom"><div className="help-card"><div className="help-icon"><CircleHelp size={17}/></div><strong>Всё под контролем</strong><p>Ваши IT-активы в одном месте.</p></div><div className="profile"><div className="avatar">А</div><div><strong>Администратор</strong><small>Рабочий аккаунт</small></div><MoreHorizontal size={18}/></div></div>
    </aside>
    {mobileOpen && <button className="sidebar-backdrop" aria-label="Закрыть меню" onClick={() => setMobileOpen(false)}/>}
    <main className="main">
      <header className="topbar"><button className="mobile-menu icon-button" aria-label="Открыть меню" onClick={() => setMobileOpen(true)}><Menu size={20}/></button><div className="breadcrumbs"><span>Рабочее пространство</span><span className="crumb-slash">/</span><strong>{current.label}</strong></div><div className="top-actions"><span className="live-dot"/> Система управления активами <div className="top-avatar">А</div></div></header>
      <div className="content">
        <div className="page-heading"><div><div className="eyebrow"><span/> IT ASSET MANAGEMENT</div><h1>{active === 'devices' ? 'Устройства' : current.label}<span className="heading-period">.</span></h1><p>{active === 'devices' ? 'Все ваши IT-активы в одном месте. Отслеживайте и управляйте инфраструктурой.' : 'Управляйте записями справочника вашей инфраструктуры.'}</p></div><div className="heading-actions">{canEdit && active === "devices" && <button className="secondary-button" onClick={() => setImporting(true)}>{"\u0418\u043c\u043f\u043e\u0440\u0442 CSV"}</button>}<button className="primary-button" onClick={() => openEditor()}><Plus size={18}/> Добавить {current.singular}</button></div></div>
        <div className="stats-grid"><Stat icon={Monitor} label="Всего устройств" value={filled('devices')} note="В вашей инфраструктуре" tone="violet"/><Stat icon={Building2} label="Компании" value={filled('companies')} note="В базе данных" tone="blue"/><Stat icon={Layers3} label="Типы устройств" value={filled('types')} note="Категории активов" tone="orange"/><Stat icon={ShieldCheck} label="Статусы" value={filled('statuses')} note="Доступно для назначения" tone="green"/></div>
        <section className="table-card"><div className="table-heading"><div><div className="section-kicker">КАТАЛОГ АКТИВОВ</div><h2>{active === 'devices' ? 'Все устройства' : current.label} <span className="count-pill">{results[active]?.error ? '—' : filtered.length}</span></h2><p>{active === 'devices' ? 'Просматривайте и управляйте вашими устройствами' : 'Просматривайте и редактируйте записи справочника'}</p></div><button className="icon-button refresh" onClick={refresh} title="Обновить данные" aria-label="Обновить данные"><RefreshCw size={17}/></button></div>
          <div className="table-toolbar"><div className="search"><Search size={17}/><input aria-label="Поиск" placeholder="Поиск по записям..." value={query} onChange={event => setQuery(event.target.value)}/><span>⌘ K</span></div><div className="toolbar-hint"><ArrowDownUp size={15}/> Всего записей: {results[active]?.error ? '—' : (results[active]?.data.length || 0)}</div></div>
          <SortingControls
            fields={availableSortFields}
            selectedFields={selectedSortFields}
            onToggleField={toggleSortField}
            direction={sortDirection}
            onChangeDirection={direction => setSortDirectionsBySection(previous => ({ ...previous, [active]: direction }))}
          />
          {notice && !editing && <div className="notice" role="status">{notice}<button onClick={() => setNotice('')} aria-label="Закрыть"><X size={16}/></button></div>}
          {results[active]?.error ? <div className="empty"><div className="empty-icon error-icon"><Database size={23}/></div><h3>Нет подключения к данным</h3><p>{results[active].error}</p><button className="secondary-button" onClick={refresh}><RefreshCw size={15}/> Повторить</button></div> : filtered.length === 0 ? <div className="empty"><div className="empty-icon"><Archive size={23}/></div><h3>{query ? 'Ничего не найдено' : 'Здесь пока пусто'}</h3><p>{query ? 'Попробуйте изменить поисковый запрос.' : `Добавьте ${current.singular}, чтобы начать работу.`}</p>{!query && canEdit && <button className="secondary-button" onClick={() => openEditor()}><Plus size={16}/> Добавить запись</button>}</div> : <div className="table-scroll"><table><thead><tr>{columns.map(column => <th key={column}>{column}</th>)}<th><span className="sr-only">Действия</span></th></tr></thead><tbody>{sortedRecords.map(item => <tr key={item.id}>
            <td><div className="identity"><div className={`item-icon ${active === 'devices' ? 'device-icon' : ''}`}>{active === 'devices' ? <Monitor size={17}/> : initials(item.name)}</div><div><strong>{item.hostname || item.name}</strong><small>{active === 'devices' ? item.domainName : `ID #${item.id}`}</small></div></div></td>
            {active === 'devices' ? <><td>{item.company?.name || lookup(data, 'companies', item.companyId)}</td><td><div>{item.deviceType?.name || lookup(data, 'types', item.deviceTypeId)}</div><small className="muted">{item.deviceModel?.name || lookup(data, 'models', item.deviceModelId)}</small></td><td className="mono">{item.ipAddress}</td><td><span className="status-badge"><span/>{item.status?.name || lookup(data, 'statuses', item.statusId)}</span></td></> : active === 'companies' ? <><td>{item.address || '—'}</td><td>{item.email || item.phoneNumber || '—'}</td></> : active === 'models' ? <><td>{lookup(data, 'manufacturers', item.manufacturerId)}</td><td>{lookup(data, 'types', item.deviceTypeId)}</td></> : <td className="muted">#{item.id}</td>}
            <td><div className="row-actions">{canEdit && <><button onClick={() => openEditor(item)} aria-label={`Изменить ${item.hostname || item.name}`} title="Изменить"><Settings2 size={16}/></button><button onClick={() => remove(item)} aria-label={`Удалить ${item.hostname || item.name}`} title="Удалить"><Trash2 size={16}/></button></>}</div></td></tr>)}</tbody></table></div>}
          <div className="table-footer"><span>Показано {results[active]?.error ? 0 : filtered.length} из {results[active]?.error ? '—' : (results[active]?.data.length || 0)} записей</span><span>CMDB <ArrowRight size={14}/></span></div>
        </section><footer className="page-footer"><span>© {new Date().getFullYear()} Nexus CMDB</span><span>Создано для порядка в инфраструктуре <span className="footer-spark">✦</span></span></footer>
      </div>
    </main>
    {importing && <DeviceImport token={token} onClose={() => setImporting(false)} onImported={async (count) => {
      setImporting(false);
      await refresh();
      setNotice(`\u0418\u043c\u043f\u043e\u0440\u0442\u0438\u0440\u043e\u0432\u0430\u043d\u043e \u0443\u0441\u0442\u0440\u043e\u0439\u0441\u0442\u0432: ${count}.`);
    }}/>} 
    {editing && <div className="modal-overlay" onClick={() => !saving && setEditing(null)}><div className="modal" role="dialog" aria-modal="true" aria-labelledby="modal-title" onClick={event => event.stopPropagation()}><div className="modal-head"><div><div className="section-kicker">{editing.id ? 'РЕДАКТИРОВАНИЕ' : 'НОВАЯ ЗАПИСЬ'}</div><h2 id="modal-title">{editing.id ? 'Изменить' : 'Добавить'} {current.singular}</h2><p>Заполните данные ниже и сохраните изменения.</p></div><button className="icon-button" onClick={() => setEditing(null)} aria-label="Закрыть"><X size={19}/></button></div><form onSubmit={save}><div className="form-grid">{fields[active].map(field => <label key={field.key} className="form-field"><span>{field.label}{field.required && <b> *</b>}</span>{field.options ? <select required={field.required} value={editing.values[field.key]} onChange={event => setEditing({ ...editing, values: { ...editing.values, [field.key]: event.target.value } })}><option value="">{field.required ? 'Выберите значение' : 'Не выбрано'}</option>{data[field.options].map(option => <option value={option.id} key={option.id}>{option.name}</option>)}</select> : <input required={field.required} type={field.type || 'text'} step={field.type === 'number' ? 'any' : undefined} placeholder={field.placeholder || field.label} value={editing.values[field.key]} onChange={event => setEditing({ ...editing, values: { ...editing.values, [field.key]: event.target.value } })}/>}</label>)}</div>{notice && <div className="form-error" role="alert">{notice}</div>}<div className="modal-actions"><button type="button" className="secondary-button" onClick={() => setEditing(null)}>Отмена</button><button className="primary-button" disabled={saving}><Check size={17}/>{saving ? 'Сохранение...' : 'Сохранить'}</button></div></form></div></div>}
  </div>;
}

function Stat({ icon: Icon, label, value, note, tone }) {
  return <div className="stat-card"><div className="stat-top"><div className={`stat-icon ${tone}`}><Icon size={19}/></div><MoreHorizontal size={17} className="stat-more"/></div><div className="stat-value">{value}</div><div className="stat-label">{label}</div><div className="stat-note"><span className={`note-dot ${tone}`}/>{note}</div></div>;
}
