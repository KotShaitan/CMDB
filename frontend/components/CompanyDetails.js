'use client';
import { useEffect, useState } from 'react';
import { X } from 'lucide-react';

export default function CompanyDetails({ companyId, token, onClose }) {
  const [company, setCompany] = useState(null);
  const [companyError, setCompanyError] = useState('');
  const [employees, setEmployees] = useState(null);
  const [employeeError, setEmployeeError] = useState('');
  useEffect(() => {
    const controller = new AbortController();
    const headers = { Authorization: `Bearer ${token}` };
    setCompany(null); setEmployees(null); setCompanyError(''); setEmployeeError('');
    fetch(`/api/v1/companies/${companyId}`, { headers, signal: controller.signal })
      .then(response => { if (!response.ok) throw new Error(); return response.json(); })
      .then(setCompany).catch(error => { if (error.name !== 'AbortError') setCompanyError('Не удалось загрузить данные компании.'); });
    fetch('/api/v1/employees', { headers, signal: controller.signal })
      .then(response => { if (!response.ok) throw new Error(); return response.json(); })
      .then(items => setEmployees(items.filter(item => item.companyId === companyId)))
      .catch(error => { if (error.name !== 'AbortError') setEmployeeError('Не удалось загрузить сотрудников компании.'); });
    return () => controller.abort();
  }, [companyId, token]);
  const fields = [['name', 'Название'], ['address', 'Адрес'], ['phoneNumber', 'Телефон'], ['email', 'Email'], ['domain', 'Домен']];
  return <div className="modal-overlay" onClick={onClose}><div className="modal" role="dialog" aria-modal="true" aria-labelledby="company-detail-title" onClick={event => event.stopPropagation()}>
    <div className="modal-head"><div><div className="section-kicker">КАРТОЧКА КОМПАНИИ</div><h2 id="company-detail-title">{company?.name || 'Компания'}</h2></div><button className="icon-button" onClick={onClose} aria-label="Закрыть"><X size={19}/></button></div>
    <div className="device-details">{companyError ? <p role="alert">{companyError}</p> : !company ? <p>Загрузка...</p> : <dl>{fields.map(([key, label]) => <div key={key}><dt>{label}</dt><dd>{company[key] ?? '—'}</dd></div>)}</dl>}
      <h3>Сотрудники компании</h3>{employeeError ? <p role="alert">{employeeError}</p> : employees === null ? <p>Загрузка...</p> : employees.length ? <ul className="device-employee-list">{employees.map(employee => <li key={employee.id}><strong>{[employee.lastName, employee.firstName, employee.middleName].filter(Boolean).join(' ')}</strong><span>{employee.email || '—'} · {employee.phoneNumber || '—'}</span></li>)}</ul> : <p>У компании нет сотрудников.</p>}
    </div></div></div>;
}
