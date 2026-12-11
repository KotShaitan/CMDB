'use client';

import { useEffect, useState } from 'react';
import SortingControls from './SortingControls';
import { sortRecords } from '../lib/sorting.mjs';

const emptyUser = { email: '', password: '', firstName: '', lastName: '', phoneNumber: '', roleIds: [] };

export default function Administration({ token }) {
  const [users, setUsers] = useState([]);
  const [roles, setRoles] = useState([]);
  const [section, setSection] = useState('users');
  const [sortFieldsBySection, setSortFieldsBySection] = useState({});
  const [sortDirectionsBySection, setSortDirectionsBySection] = useState({});
  const [editing, setEditing] = useState(null);
  const [message, setMessage] = useState('');
  const [saving, setSaving] = useState(false);

  async function request(path, options = {}) {
    const response = await fetch(`/api/v1/${path}`, {
      ...options,
      headers: { 'Content-Type': 'application/json', Authorization: `Bearer ${token}` },
    });
    if (!response.ok) {
      throw new Error(await response.text() || 'Ошибка запроса');
    }
    if (response.status === 204) {
      return null;
    }
    return await response.json();
  }

  async function refresh() {
    try {
      const [loadedUsers, loadedRoles] = await Promise.all([request('users'), request('roles')]);
      setUsers(loadedUsers);
      setRoles(loadedRoles);
    } catch (error) {
      setMessage(error.message);
    }
  }

  useEffect(() => {
    refresh();
  }, [token]);

  function openUser(user) {
    if (user) {
      setEditing({ ...emptyUser, ...user, password: '', roleIds: user.roles.map(role => role.id) });
    } else {
      setEditing({ ...emptyUser, roleIds: [] });
    }
    setMessage('');
  }

  function openRole(role) {
    setEditing(role ? { id: role.id, name: role.name } : { name: '' });
    setMessage('');
  }

  async function save(event) {
    event.preventDefault();
    setSaving(true);
    setMessage('');
    try {
      const body = { ...editing };
      delete body.roles;
      if (section === 'users' && !body.password) {
        body.password = null;
      }
      await request(`${section}${editing.id ? `/${editing.id}` : ''}`, {
        method: editing.id ? 'PUT' : 'POST',
        body: JSON.stringify(body),
      });
      setEditing(null);
      await refresh();
      setMessage('Изменения сохранены.');
    } catch (error) {
      setMessage(error.message);
    } finally {
      setSaving(false);
    }
  }

  async function remove(item) {
    if (!window.confirm(`Удалить ${item.email || item.name}?`)) {
      return;
    }
    try {
      await request(`${section}/${item.id}`, { method: 'DELETE' });
      await refresh();
      setMessage('Запись удалена.');
    } catch (error) {
      setMessage(error.message);
    }
  }

  const items = section === 'users' ? users : roles;
  const availableSortFields = section === 'users'
    ? [
      { key: 'id', label: 'ID' },
      { key: 'email', label: 'Email' },
      { key: 'firstName', label: '???' },
      { key: 'lastName', label: '???????' },
      { key: 'phoneNumber', label: '???????' },
      { key: 'roles', label: '????' },
    ]
    : [{ key: 'id', label: 'ID' }, { key: 'name', label: '????????' }];
  const selectedSortFields = sortFieldsBySection[section] || [];
  const sortDirection = sortDirectionsBySection[section] || 'ascending';

  function toggleSortField(fieldKey) {
    setSortFieldsBySection(previous => {
      const currentFields = previous[section] || [];
      const nextFields = currentFields.includes(fieldKey)
        ? currentFields.filter(key => key !== fieldKey)
        : [...currentFields, fieldKey];

      return { ...previous, [section]: nextFields };
    });
  }

  function getSortValue(item, fieldKey) {
    if (fieldKey === 'roles') {
      return (item.roles || []).map(role => role.name).sort().join(', ');
    }
    return item[fieldKey];
  }

  const sortedItems = sortRecords(items, selectedSortFields, getSortValue, sortDirection);
  return <main className="admin-page">
    <div className="page-heading">
      <div><div className="eyebrow">УПРАВЛЕНИЕ ДОСТУПОМ</div><h1>Пользователи и роли<span className="heading-period">.</span></h1><p>Управляйте учётными записями и назначением ролей.</p></div>
      <button className="primary-button" onClick={() => section === 'users' ? openUser() : openRole()}>Добавить {section === 'users' ? 'пользователя' : 'роль'}</button>
    </div>
    <div className="admin-tabs">
      <button className={section === 'users' ? 'active' : ''} onClick={() => { setSection('users'); setEditing(null); setMessage(''); }}>Пользователи</button>
      <button className={section === 'roles' ? 'active' : ''} onClick={() => { setSection('roles'); setEditing(null); setMessage(''); }}>Роли</button>
    </div>
    <SortingControls
      fields={availableSortFields}
      selectedFields={selectedSortFields}
      onToggleField={toggleSortField}
      direction={sortDirection}
      onChangeDirection={direction => setSortDirectionsBySection(previous => ({ ...previous, [section]: direction }))}
    />
    {message && !editing && <div className="notice" role="status">{message}</div>}
    <div className="table-card table-scroll"><table><thead><tr><th>{section === 'users' ? 'Email' : 'Роль'}</th><th>{section === 'users' ? 'Имя' : 'Идентификатор'}</th>{section === 'users' && <><th>Телефон</th><th>Роли</th></>}<th>Действия</th></tr></thead><tbody>
      {sortedItems.map(item => <tr key={item.id}><td>{item.email || item.name}</td><td>{section === 'users' ? [item.firstName, item.lastName].filter(Boolean).join(' ') || '—' : item.id}</td>{section === 'users' && <><td>{item.phoneNumber || '—'}</td><td>{item.roles.map(role => role.name).join(', ') || '—'}</td></>}<td><button className="secondary-button" onClick={() => section === 'users' ? openUser(item) : openRole(item)}>Изменить</button> <button className="secondary-button" onClick={() => remove(item)}>Удалить</button></td></tr>)}
    </tbody></table>{items.length === 0 && <div className="empty">Записей пока нет.</div>}</div>
    {editing && <div className="modal-overlay"><div className="modal" role="dialog" aria-modal="true"><div className="modal-head"><h2>{editing.id ? 'Редактировать' : 'Добавить'} {section === 'users' ? 'пользователя' : 'роль'}</h2><button className="icon-button" onClick={() => setEditing(null)}>×</button></div><form onSubmit={save}>
      {section === 'roles' ? <label className="form-field">Название<input required value={editing.name} onChange={event => setEditing({ ...editing, name: event.target.value })} /></label> : <div className="form-grid">
        {[['email', 'Email', 'email'], ['password', editing.id ? 'Новый пароль (необязательно)' : 'Пароль', 'password'], ['firstName', 'Имя', 'text'], ['lastName', 'Фамилия', 'text'], ['phoneNumber', 'Телефон', 'text']].map(([key, label, type]) => <label className="form-field" key={key}>{label}<input type={type} required={key === 'email' || (key === 'password' && !editing.id)} minLength={key === 'password' ? 8 : undefined} value={editing[key] || ''} onChange={event => setEditing({ ...editing, [key]: event.target.value })} /></label>)}
        <fieldset className="role-picker"><legend>Роли</legend>{roles.map(role => <label key={role.id}><input type="checkbox" checked={editing.roleIds.includes(role.id)} onChange={event => setEditing({ ...editing, roleIds: event.target.checked ? [...editing.roleIds, role.id] : editing.roleIds.filter(id => id !== role.id) })} /> {role.name}</label>)}</fieldset>
      </div>}
      {message && <div className="form-error" role="alert">{message}</div>}
      <div className="modal-actions"><button type="button" className="secondary-button" onClick={() => setEditing(null)}>Отмена</button><button className="primary-button" disabled={saving}>Сохранить</button></div>
    </form></div></div>}
  </main>;
}
