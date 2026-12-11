'use client';

import { useState } from 'react';
import Dashboard from './Dashboard';
import Administration from './Administration';

export default function Authentication() {
  const [token, setToken] = useState('');
  const [roles, setRoles] = useState([]);
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [firstName, setFirstName] = useState('');
  const [lastName, setLastName] = useState('');
  const [phoneNumber, setPhoneNumber] = useState('');
  const [registering, setRegistering] = useState(false);
  const [administration, setAdministration] = useState(false);
  const [message, setMessage] = useState('');
  const [loading, setLoading] = useState(false);

  async function submit(event) {
    event.preventDefault();
    setLoading(true);
    setMessage('');
    try {
      const body = registering ? { email, password, firstName, lastName, phoneNumber } : { email, password };
      const response = await fetch(`/api/v1/auth/${registering ? 'register' : 'login'}`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(body),
      });
      if (!response.ok) {
        throw new Error(registering ? 'Не удалось зарегистрироваться. Проверьте данные и попробуйте снова.' : 'Неверный email или пароль.');
      }
      if (registering) {
        setRegistering(false);
        setMessage('Регистрация завершена. Войдите в аккаунт.');
      } else {
        const result = await response.json();
        const encodedPayload = result.token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/');
        const claims = JSON.parse(atob(encodedPayload));
        const tokenRoles = claims['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] || claims.role || [];
        setRoles(Array.isArray(tokenRoles) ? tokenRoles : [tokenRoles]);
        setToken(result.token);
        setPassword('');
      }
    } catch (error) {
      setMessage(error.message || 'Не удалось подключиться к серверу.');
    } finally {
      setLoading(false);
    }
  }

  if (token) {
    return <>
      <div className="session-bar">
        <span>{email} · {roles.join(', ')}</span>
        {roles.includes('admin') && <button onClick={() => setAdministration(!administration)}>{administration ? 'К устройствам' : 'Пользователи и роли'}</button>}
        <button onClick={() => { setToken(''); setRoles([]); setAdministration(false); }}>Выйти</button>
      </div>
      {administration ? <Administration token={token} /> : <Dashboard token={token} roles={roles} initialResults={{}} />}
    </>;
  }

  return <main className="auth-page">
    <div className="auth-card">
      <div className="eyebrow">NEXUS · IT ASSET MANAGEMENT</div>
      <h1>{registering ? 'Создать аккаунт' : 'Вход в CMDB'}<span className="heading-period">.</span></h1>
      <p>{registering ? 'Новые пользователи получают доступ аудитора.' : 'Войдите, чтобы управлять инфраструктурой.'}</p>
      <form onSubmit={submit} className="auth-form">
        <label className="form-field">Email<input type="email" value={email} required onChange={event => setEmail(event.target.value)} /></label>
        <label className="form-field">Пароль<input type="password" value={password} minLength={registering ? 8 : undefined} required onChange={event => setPassword(event.target.value)} /></label>
        {registering && <>
          <label className="form-field">Имя<input value={firstName} onChange={event => setFirstName(event.target.value)} /></label>
          <label className="form-field">Фамилия<input value={lastName} onChange={event => setLastName(event.target.value)} /></label>
          <label className="form-field">Телефон<input value={phoneNumber} onChange={event => setPhoneNumber(event.target.value)} /></label>
        </>}
        {message && <div className="form-error" role="status">{message}</div>}
        <button className="primary-button" disabled={loading}>{loading ? 'Подождите…' : registering ? 'Зарегистрироваться' : 'Войти'}</button>
      </form>
      <button className="auth-switch" onClick={() => { setRegistering(!registering); setMessage(''); }}>{registering ? 'Уже есть аккаунт? Войти' : 'Нет аккаунта? Зарегистрироваться'}</button>
    </div>
  </main>;
}
