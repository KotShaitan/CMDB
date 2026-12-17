'use client';
import { useEffect, useState } from 'react';
import { X } from 'lucide-react';
const rel = (d, data, key, list) => d[key]?.name ?? data[list]?.find(x => x.id === d[key + 'Id'])?.name ?? '—';
export const deviceColumns = [
  {key:'Id',label:'ID',value:d=>d.id},
  {key:'Company',label:'Компания',value:(d,a)=>rel(d,a,'company','companies')},
  {key:'DeviceType',label:'Тип',value:(d,a)=>rel(d,a,'deviceType','types')},
  {key:'DeviceModel',label:'Модель',value:(d,a)=>rel(d,a,'deviceModel','models')},
  {key:'OperatingSystem',label:'Операционная система',value:(d,a)=>rel(d,a,'operatingSystem','operating-systems')},
  {key:'Status',label:'Статус',value:(d,a)=>rel(d,a,'status','statuses')},
  {key:'SerialNumber',label:'Серийный номер',value:d=>d.serialNumber || '—'},
  {key:'IPAddress',label:'IP',value:d=>d.ipAddress || '—'},
  {key:'Hostname',label:'Hostname',value:d=>d.hostname || '—'},
  {key:'DomainName',label:'Domainname',value:d=>d.domainName || '—'},
  {key:'Location',label:'Расположение',value:d=>d.location ?? '—'},
  {key:'Percent',label:'Процент',value:d=>d.percent},
];
export default function DeviceViews({token,selected,onChange,mode="manage",onClose,onApply,onSelectionChange}) {
  const [fields,setFields]=useState([]), [views,setViews]=useState([]), [id,setId]=useState(''), [name,setName]=useState(''), [error,setError]=useState(''), [busy,setBusy]=useState(false);
  const headers={Authorization:`Bearer ${token}`};
  async function load() {
    try {
      const responses=await Promise.all(['device-view-fields','device-views'].map(path=>fetch(`/api/v1/${path}`,{headers,cache:'no-store'})));
      if(responses.some(r=>!r.ok)) throw new Error('Не удалось загрузить представления.');
      const [f,v]=await Promise.all(responses.map(r=>r.json())); setFields(f); setViews(v); setError('');
    } catch(e) {setError(e.message);}
  }
  useEffect(()=>{load();},[token]);
  function choose(value) {setId(value); onSelectionChange?.(value); const view=views.find(v=>String(v.id)===value); setName(view?.name || ''); if(view) onChange(view.fields.map(f=>f.name).filter(key=>deviceColumns.some(c=>c.key===key))); }
  async function save(update) {
    const fieldIds=selected.map(key=>fields.find(f=>f.name===key)?.id).filter(x=>x!=null);
    if(!name.trim() || !fieldIds.length){setError('Укажите название и выберите хотя бы одно поддерживаемое поле.');return;}
    setBusy(true);setError('');
    try {const response=await fetch(`/api/v1/device-views${update?`/${id}`:''}`,{method:update?'PUT':'POST',headers:{...headers,'Content-Type':'application/json'},body:JSON.stringify({name:name.trim(),fieldIds})}); if(!response.ok) throw new Error('Не удалось сохранить представление.'); const view=await response.json(); await load();setId(String(view.id));onSelectionChange?.(String(view.id));onChange(view.fields.map(f=>f.name));if(mode === "save") onClose();} catch(e){setError(e.message);} finally{setBusy(false);}
  }
  async function exportView() {
    if (!id) return;
    setBusy(true); setError('');
    let url;
    try {
      const response = await fetch(`/api/v1/device-views/${id}/export`, { headers, cache: 'no-store' });
      if (!response.ok) throw new Error(`Не удалось экспортировать представление (ошибка ${response.status}).`);
      url = URL.createObjectURL(await response.blob());
      const link = document.createElement('a');
      link.href = url;
      link.download = `device-view-${id}.csv`;
      document.body.appendChild(link);
      link.click();
      link.remove();
    } catch (e) { setError(e.message || 'Не удалось экспортировать представление.'); }
    finally { if (url) URL.revokeObjectURL(url); setBusy(false); }
  }
  const savedView = views.find(view => String(view.id) === id);
  const hasUnsavedFields = savedView && JSON.stringify(selected) !== JSON.stringify(savedView.fields.map(field => field.name));
  async function remove(){if(!id || !window.confirm('Удалить выбранное представление?'))return;setBusy(true);try{const r=await fetch(`/api/v1/device-views/${id}`,{method:'DELETE',headers});if(!r.ok)throw new Error('Не удалось удалить представление.');setId('');setName('');onSelectionChange?.('');await load();}catch(e){setError(e.message);}finally{setBusy(false);}}
  const content = <div className="device-views">
    {mode === 'manage' && <><h2>Пользовательские представления</h2><p>Выберите представление, чтобы применить его поля к таблице устройств.</p></>}
    <div className="view-actions">
      {mode === 'manage' && <label>Представление <select value={id} onChange={e=>choose(e.target.value)}><option value="">Не выбрано</option>{views.map(v=><option key={v.id} value={v.id}>{v.name}</option>)}</select></label>}
      <input aria-label="Название представления" placeholder="Название представления" maxLength={200} value={name} onChange={e=>setName(e.target.value)}/>
      <button className="secondary-button" disabled={busy||!fields.length} onClick={()=>save(false)}>Сохранить новое</button>
      {mode === 'manage' && id && <><button className="secondary-button" disabled={busy} onClick={onApply}>Открыть устройства</button><button className="secondary-button" disabled={busy} onClick={()=>save(true)}>Обновить</button><button className="secondary-button" disabled={busy} onClick={exportView}>Экспорт CSV</button><button className="secondary-button" disabled={busy} onClick={remove}>Удалить</button></>}
    </div>
    {mode === 'manage' && id && <p>Поля: {selected.map(key=>deviceColumns.find(column=>column.key===key)?.label || key).join(', ') || 'нет'}</p>}
    {hasUnsavedFields && <p>Экспортируются сохранённые поля представления. Чтобы включить изменения, сначала нажмите «Обновить».</p>}
    {error && <div className="form-error" role="alert">{error} <button type="button" onClick={load}>Повторить загрузку</button></div>}
  </div>;
  if (mode !== 'save') return content;
  return <div className="modal-overlay" onClick={()=>!busy && onClose()}><div className="modal" role="dialog" aria-modal="true" aria-labelledby="save-view-title" onClick={event=>event.stopPropagation()}><div className="modal-head"><h2 id="save-view-title">Сохранить как представление</h2><button className="icon-button" onClick={onClose} disabled={busy} aria-label="Закрыть"><X size={19}/></button></div>{content}</div></div>;
}
const labels={id:'ID',deviceTypeId:'ID типа',deviceType:'Тип',deviceModelId:'ID модели',deviceModel:'Модель',operatingSystemId:'ID ОС',operatingSystem:'Операционная система',statusId:'ID статуса',status:'Статус',companyId:'ID компании',company:'Компания',serialNumber:'Серийный номер',hostname:'Hostname',ipAddress:'IP',domainName:'Domainname',percent:'Процент',name:'Имя устройства',location:'Расположение'};
export function DeviceDetails({device,data,token,onClose,onOpenCompany}) {
 const [detail,setDetail]=useState(device),[error,setError]=useState(''),[software,setSoftware]=useState(null),[softwareError,setSoftwareError]=useState('');
 useEffect(()=>{const controller=new AbortController();fetch(`/api/v1/devices/${device.id}`,{headers:{Authorization:`Bearer ${token}`},signal:controller.signal}).then(r=>{if(!r.ok)throw new Error();return r.json();}).then(setDetail).catch(e=>{if(e.name!=='AbortError')setError('Не удалось загрузить полную карточку. Показаны данные из списка.');});return()=>controller.abort();},[device.id,token]);
 useEffect(()=>{const controller=new AbortController();fetch(`/api/devices/${device.id}/software`,{headers:{Authorization:`Bearer ${token}`},signal:controller.signal}).then(r=>{if(!r.ok)throw new Error();return r.json();}).then(setSoftware).catch(e=>{if(e.name!=='AbortError')setSoftwareError('Не удалось загрузить ПО устройства.');});return()=>controller.abort();},[device.id,token]);
 return <div className="modal-overlay" onClick={onClose}><div className="modal" role="dialog" aria-modal="true" aria-labelledby="device-detail-title" onClick={e=>e.stopPropagation()}><div className="modal-head"><div><div className="section-kicker">КАРТОЧКА УСТРОЙСТВА</div><h2 id="device-detail-title">{detail.name||detail.hostname||`Устройство #${detail.id}`}</h2></div><button className="icon-button" onClick={onClose} aria-label="Закрыть"><X size={19}/></button></div><div className="device-details">{error&&<div className="form-error" role="alert">{error}</div>}<dl>{detail.companyId != null && <div><dt>Компания</dt><dd><button type="button" className="device-name-link" onClick={() => onOpenCompany(detail.companyId)}>{detail.company?.name || data.companies?.find(company => company.id === detail.companyId)?.name || 'Открыть компанию'}</button></dd></div>}{Object.entries(detail).filter(([key]) => key !== 'company' && (key === 'id' || !/id$/i.test(key))).map(([key,value])=><div key={key}><dt>{labels[key]||key}</dt><dd>{value==null||value===''?'—':typeof value==='object'?<DetailValue value={value}/>:String(value)}</dd></div>)}</dl><h3>Программное обеспечение</h3>{softwareError ? <p role="alert">{softwareError}</p> : software === null ? <p>Загрузка...</p> : software.length ? <ul>{software.map(item => <li key={item.id}>{item.name}{item.version ? ` — ${item.version}` : ""}</li>)}</ul> : <p>Не назначено.</p>}</div></div></div>;
}

const nestedLabels = { ...labels, name: 'Название', version: 'Версия', architecture: 'Архитектура', core: 'Ядро', address: 'Адрес', phoneNumber: 'Телефон', email: 'Email', domain: 'Домен' };

function DetailValue({value}) {
  if (value == null || value === '') return '—';
  if (Array.isArray(value)) return value.length ? <ul>{value.map((item,index)=><li key={item?.id ?? index}><DetailValue value={item}/></li>)}</ul> : '—';
  if (typeof value === 'object') return <dl className="nested-details">{Object.entries(value).filter(([key]) => !/id$/i.test(key)).map(([key,item])=><div key={key}><dt>{nestedLabels[key] || key}</dt><dd><DetailValue value={item}/></dd></div>)}</dl>;
  return String(value);
}