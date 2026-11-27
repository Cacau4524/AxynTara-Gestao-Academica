const $ = (selector, root = document) => root.querySelector(selector);
const state = { token: null, claims: {}, role: '', view: 'dashboard', data: {}, editing: null, busy: false };

const pages = {
  students: { title: 'Alunos', noun: 'aluno', route: '/api/students', description: 'Cadastros de alunos vinculados às turmas e ao histórico de notas.', columns: [['Aluno', r => `<span class="cell-primary">${esc(r.fullName)}</span><span class="cell-secondary">Matrícula ${esc(r.enrollmentNumber)}</span>`], ['E-mail', r => esc(r.email)], ['Situação', r => activeBadge(r.isActive)]], fields: [{ name: 'fullName', label: 'Nome completo', required: true, max: 160 }, { name: 'email', label: 'E-mail', type: 'email', required: true, max: 254 }, { name: 'cpf', label: 'CPF', required: true, hint: 'Informe os 11 dígitos do CPF.' }, { name: 'enrollmentNumber', label: 'Número de matrícula', required: true, max: 32 }, { name: 'isActive', label: 'Cadastro ativo', type: 'checkbox', default: true }] },
  professors: { title: 'Professores', noun: 'professor', route: '/api/professors', description: 'Professores responsáveis por conduzir as turmas da instituição.', columns: [['Professor', r => `<span class="cell-primary">${esc(r.fullName)}</span><span class="cell-secondary">Registro ${esc(r.staffNumber)}</span>`], ['E-mail', r => esc(r.email)], ['Situação', r => activeBadge(r.isActive)]], fields: [{ name: 'fullName', label: 'Nome completo', required: true, max: 160 }, { name: 'email', label: 'E-mail', type: 'email', required: true, max: 254 }, { name: 'cpf', label: 'CPF', required: true }, { name: 'staffNumber', label: 'Número de registro', required: true, max: 32 }, { name: 'isActive', label: 'Cadastro ativo', type: 'checkbox', default: true }] },
  disciplines: { title: 'Disciplinas', noun: 'disciplina', route: '/api/disciplines', description: 'Componentes curriculares disponíveis para formar as turmas.', columns: [['Disciplina', r => `<span class="cell-primary">${esc(r.name)}</span><span class="cell-secondary">${esc(r.code)}</span>`], ['Descrição', r => esc(r.description || '—')]], fields: [{ name: 'name', label: 'Nome da disciplina', required: true, max: 100 }, { name: 'code', label: 'Código', required: true, max: 20 }, { name: 'description', label: 'Descrição', type: 'textarea', max: 500, full: true }] },
  classes: { title: 'Turmas', noun: 'turma', route: '/api/classes', description: 'Turmas por ano letivo, disciplina e professor responsável.', columns: [['Turma', r => `<span class="cell-primary">${esc(r.name)}</span><span class="cell-secondary">Ano letivo ${r.academicYear}</span>`], ['Disciplina', r => esc(r.disciplineName)], ['Professor', r => esc(r.professorName)], ['Situação', r => activeBadge(r.isActive)]], fields: [{ name: 'name', label: 'Nome da turma', required: true, max: 80 }, { name: 'academicYear', label: 'Ano letivo', type: 'number', required: true, min: 2000, max: 2100 }, { name: 'disciplineId', label: 'Disciplina', type: 'select', source: 'disciplines', required: true }, { name: 'professorId', label: 'Professor', type: 'select', source: 'professors', required: true }, { name: 'isActive', label: 'Turma ativa', type: 'checkbox', default: true }] },
  enrollments: { title: 'Matrículas', noun: 'matrícula', route: '/api/enrollments', description: 'Vínculos entre alunos e turmas cadastradas.', columns: [['Aluno', r => `<span class="cell-primary">${esc(r.studentName)}</span>`], ['Turma', r => esc(r.schoolClassName)], ['Disciplina', r => esc(r.disciplineName)], ['Ano', r => String(r.academicYear)], ['Data', r => date(r.enrolledAtUtc)]], fields: [{ name: 'studentId', label: 'Aluno', type: 'select', source: 'students', required: true }, { name: 'schoolClassId', label: 'Turma', type: 'select', source: 'classes', required: true }], noEdit: true },
  grades: { title: 'Notas', noun: 'nota', route: '/api/grades', description: 'Avaliações registradas para as matrículas dos alunos.', columns: [['Aluno', r => `<span class="cell-primary">${esc(r.studentName)}</span>`], ['Turma', r => esc(r.schoolClassName)], ['Disciplina', r => esc(r.disciplineName)], ['Avaliação', r => esc(r.assessmentName)], ['Nota', r => `<span class="cell-primary">${Number(r.value).toFixed(2)}</span>`], ['Lançada em', r => date(r.recordedAtUtc)]], fields: [{ name: 'enrollmentId', label: 'Aluno · turma · disciplina', type: 'select', source: 'enrollments', required: true }, { name: 'assessmentName', label: 'Nome da avaliação', required: true, max: 100 }, { name: 'value', label: 'Nota (0 a 10)', type: 'number', required: true, min: 0, max: 10, step: .01 }] }
};

function esc(value) { return String(value ?? '').replace(/[&<>"']/g, ch => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' })[ch]); }
function date(value) { return value ? new Intl.DateTimeFormat('pt-BR', { dateStyle: 'medium' }).format(new Date(value)) : '—'; }
function activeBadge(active) { return `<span class="badge ${active ? 'badge-active' : 'badge-inactive'}">${active ? 'Ativo' : 'Inativo'}</span>`; }
function isAdmin() { return state.role === 'Admin' || state.role === 'Administrator'; }
function canManageGrades() { return isAdmin() || state.role === 'Professor'; }
function decodeToken(token) {
  try { const payload = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/'); return JSON.parse(decodeURIComponent(atob(payload).split('').map(c => `%${c.charCodeAt(0).toString(16).padStart(2, '0')}`).join(''))); }
  catch { return {}; }
}
function setConnection(online) {
  const badge = $('#connectionState');
  badge.classList.toggle('is-offline', !online);
  badge.lastChild.textContent = online ? 'API disponível' : 'API indisponível';
}

async function api(path, options = {}) {
  const headers = new Headers(options.headers || {});
  if (state.token) headers.set('Authorization', `Bearer ${state.token}`);
  if (options.body !== undefined) headers.set('Content-Type', 'application/json');
  let response;
  try { response = await fetch(path, { ...options, headers, body: options.body === undefined ? undefined : JSON.stringify(options.body) }); }
  catch { setConnection(false); throw new Error('Não foi possível acessar a API. Verifique a conexão e tente novamente.'); }
  setConnection(response.status !== 502 && response.status !== 503 && response.status !== 504);
  if (response.status === 401 && path !== '/api/auth/login') { logout(false); throw new Error('Sua sessão expirou. Entre novamente.'); }
  if (!response.ok) {
    let problem = {};
    try { problem = await response.json(); } catch { /* resposta sem corpo JSON */ }
    const validation = problem.errors ? Object.values(problem.errors).flat().join(' ') : '';
    throw new Error(validation || problem.detail || problem.title || `A solicitação falhou (${response.status}).`);
  }
  if (response.status === 204) return null;
  const text = await response.text();
  return text ? JSON.parse(text) : null;
}

function startApp(token) {
  state.token = token;
  sessionStorage.setItem('academicToken', token);
  state.claims = decodeToken(token);
  const roles = state.claims.role || state.claims['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] || [];
  state.role = Array.isArray(roles) ? roles[0] : roles;
  const email = state.claims.email || state.claims['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'] || 'Usuário';
  $('#accountName').textContent = email;
  $('#accountRole').textContent = state.role === 'Professor' ? 'Professor' : 'Administrador';
  $('#accountInitials').textContent = email.slice(0, 2).toUpperCase();
  document.querySelectorAll('[data-admin-only]').forEach(element => { element.hidden = !isAdmin(); });
  $('#loginScreen').hidden = true;
  $('#appShell').hidden = false;
  state.view = 'dashboard';
  renderPage();
}

function logout(showMessage = true) {
  sessionStorage.removeItem('academicToken');
  state.token = null; state.claims = {}; state.role = ''; state.data = {};
  $('#appShell').hidden = true; $('#loginScreen').hidden = false;
  $('#loginPassword').value = '';
  if (showMessage) $('#loginEmail').focus();
}

async function load(resource, query = '') {
  const payload = await api(`${pages[resource].route}${query}`);
  state.data[resource] = Array.isArray(payload) ? payload : [];
  return state.data[resource];
}

function setPageBusy(busy) { $('#pageContent').setAttribute('aria-busy', String(busy)); }
async function renderPage() {
  if (!state.token) return;
  setPageBusy(true);
  $('#pageContent').innerHTML = '<div class="loading-state" role="status">Carregando informações da instituição…</div>';
  const pageTitle = state.view === 'dashboard' ? 'Visão geral' : pages[state.view]?.title;
  $('#breadcrumbCurrent').textContent = pageTitle || 'Visão geral';
  document.querySelectorAll('.nav-link[data-view]').forEach(button => button.classList.toggle('is-active', button.dataset.view === state.view));
  try {
    if (state.view === 'dashboard') await renderDashboard();
    else if (pages[state.view]) await renderResourcePage(state.view);
  } catch (error) {
    $('#pageContent').innerHTML = `<div class="status-message" role="alert">${esc(error.message)}</div><button class="button button-secondary" id="retryLoad" type="button">Tentar novamente</button>`;
    $('#retryLoad').addEventListener('click', renderPage);
  } finally {
    setPageBusy(false);
    $('#pageContent h1')?.focus();
  }
}

async function renderDashboard() {
  const resources = ['students', ...(isAdmin() ? ['professors'] : []), 'disciplines', 'classes', 'enrollments', 'grades'];
  await Promise.all(resources.map(key => load(key)));
  const cards = [
    ['Alunos', state.data.students.length, 'Cadastros acadêmicos', iconPeople()],
    ...(isAdmin() ? [['Professores', state.data.professors.length, 'Corpo docente', iconPerson()]] : []),
    ['Disciplinas', state.data.disciplines.length, 'Componentes curriculares', iconBook()],
    ['Turmas ativas', state.data.classes.filter(item => item.isActive).length, 'Organizadas por ano letivo', iconCalendar()]
  ];
  $('#pageContent').innerHTML = `
    <header class="page-heading"><div><p class="eyebrow">PAINEL ACADÊMICO</p><h1 tabindex="-1">Visão geral</h1><p>Acompanhe os registros acadêmicos da sua instituição.</p></div>${isAdmin() ? '<div class="heading-actions"><button class="button button-primary" type="button" data-create="students">Cadastrar aluno</button><button class="button button-secondary" type="button" data-create="classes">Nova turma</button></div>' : ''}</header>
    <div class="metric-grid">${cards.map(([label, value, foot, icon]) => `<article class="metric-card"><div class="metric-top"><span>${label}</span><span class="metric-icon" aria-hidden="true">${icon}</span></div><strong class="metric-value">${value}</strong><div class="metric-foot">${foot}</div></article>`).join('')}</div>
    <div class="summary-grid"><section class="content-card"><div class="card-heading"><div><h2>Últimas notas</h2><p>Registros reais lançados na plataforma.</p></div><button class="row-action" type="button" data-view="grades">Ver todas</button></div>${renderTable('grades', state.data.grades.slice().sort((a,b) => new Date(b.recordedAtUtc)-new Date(a.recordedAtUtc)).slice(0,6), true)}</section>
    <section class="content-card"><div class="card-heading"><div><h2>Acesso rápido</h2><p>Vá direto às áreas mais utilizadas.</p></div></div><div class="quick-actions"><button class="quick-action" type="button" data-view="students">Alunos <span>${state.data.students.length} registros</span></button><button class="quick-action" type="button" data-view="enrollments">Matrículas <span>${state.data.enrollments.length} registros</span></button><button class="quick-action" type="button" data-view="grades">Notas <span>${state.data.grades.length} registros</span></button></div></section></div>`;
  attachPageActions();
}

async function renderResourcePage(key) {
  const rows = await load(key);
  const config = pages[key];
  $('#pageContent').innerHTML = `<header class="page-heading"><div><p class="eyebrow">CADASTROS ACADÊMICOS</p><h1 tabindex="-1">${config.title}</h1><p>${config.description}</p></div>${isAdmin() && !config.noEdit ? `<div class="heading-actions"><button class="button button-primary" type="button" data-create="${key}">Novo ${config.noun}</button></div>` : key === 'grades' && canManageGrades() ? '<div class="heading-actions"><button class="button button-primary" type="button" data-create="grades">Lançar nota</button></div>' : ''}</header>
    <section class="content-card"><div class="card-heading"><div><h2>Registros</h2><p>Informações sincronizadas com o banco de dados.</p></div><div class="card-tools"><label class="visually-hidden" for="tableSearch">Buscar em ${config.title}</label><input id="tableSearch" class="search-box" type="search" placeholder="Buscar ${config.noun}…" autocomplete="off"><span id="rowCount" class="record-count">${rows.length} registros</span></div></div><div id="tableHost">${renderTable(key, rows)}</div></section>`;
  $('#tableSearch').addEventListener('input', event => {
    const term = event.target.value.trim().toLocaleLowerCase('pt-BR');
    const filtered = rows.filter(row => Object.values(row).some(value => String(value ?? '').toLocaleLowerCase('pt-BR').includes(term)));
    $('#rowCount').textContent = `${filtered.length} ${filtered.length === 1 ? 'registro' : 'registros'}`;
    $('#tableHost').innerHTML = renderTable(key, filtered);
    attachPageActions();
  });
  attachPageActions();
}

function renderTable(key, rows, compact = false) {
  const config = pages[key];
  const columns = config.columns.filter(([title]) => !(key === 'students' && title === 'E-mail' && !isAdmin()));
  const headers = columns.map(([title]) => `<th scope="col">${title}</th>`).join('');
  const canWrite = key === 'grades' ? canManageGrades() : isAdmin() && !config.noEdit;
  const hasActions = key === 'students' || (key === 'enrollments' && isAdmin()) || canWrite;
  const actionHeader = hasActions ? '<th scope="col"><span class="visually-hidden">Ações</span></th>' : '';
  if (!rows.length) return `<div class="empty-state"><strong>Nenhum registro encontrado</strong>${key === 'grades' ? 'As notas lançadas aparecerão aqui.' : `Quando houver ${config.noun} cadastrados, eles aparecerão aqui.`}</div>`;
  const body = rows.map(row => {
    let actions = '';
    if (key === 'students') actions += `<button class="row-action" type="button" data-average="${row.id}" data-name="${esc(row.fullName)}">Média</button>${canWrite ? `<button class="row-action" type="button" data-grade-student="${row.id}">Lançar nota</button>` : ''}`;
    if (canWrite && key === 'grades') actions += `<button class="row-action" type="button" data-edit="${key}" data-id="${row.id}">Editar</button><button class="row-action danger" type="button" data-delete="${key}" data-id="${row.id}">Excluir</button>`;
    else if (canWrite && !config.noEdit) actions += `<button class="row-action" type="button" data-edit="${key}" data-id="${row.id}">Editar</button><button class="row-action danger" type="button" data-delete="${key}" data-id="${row.id}">Excluir</button>`;
    if (key === 'enrollments' && isAdmin()) actions += `<button class="row-action danger" type="button" data-delete="${key}" data-id="${row.id}">Cancelar matrícula</button>`;
    return `<tr>${columns.map(([, render]) => `<td>${render(row)}</td>`).join('')}${hasActions ? `<td><div class="row-actions">${actions}</div></td>` : ''}</tr>`;
  }).join('');
  return `<div class="table-scroll"><table class="data-table${compact ? ' compact-table' : ''}"><thead><tr>${headers}${actionHeader}</tr></thead><tbody>${body}</tbody></table></div>`;
}

function attachPageActions() {
  document.querySelectorAll('[data-view]').forEach(button => button.onclick = () => navigate(button.dataset.view));
  document.querySelectorAll('[data-create]').forEach(button => button.onclick = () => openEditor(button.dataset.create));
  document.querySelectorAll('[data-edit]').forEach(button => button.onclick = () => openEditor(button.dataset.edit, Number(button.dataset.id)));
  document.querySelectorAll('[data-delete]').forEach(button => button.onclick = () => deleteRecord(button.dataset.delete, Number(button.dataset.id)));
  document.querySelectorAll('[data-average]').forEach(button => button.onclick = () => showAverage(Number(button.dataset.average), button.dataset.name));
  document.querySelectorAll('[data-grade-student]').forEach(button => button.onclick = () => openGradeForStudent(Number(button.dataset.gradeStudent)));
}

function navigate(view) {
  if (view !== 'dashboard' && !pages[view]) return;
  state.view = view; $('#appShell').classList.remove('menu-open'); $('#menuToggle').setAttribute('aria-expanded', 'false');
  renderPage();
}

async function choicesFor(field, preset = {}) {
  if (field.source === 'enrollments') {
    let enrollments = await load('enrollments');
    if (preset.enrollmentIds) {
      const permittedIds = new Set(preset.enrollmentIds);
      enrollments = enrollments.filter(item => permittedIds.has(item.id));
    }
    return enrollments.map(item => ({ id: item.id, text: `${item.studentName} · ${item.schoolClassName} · ${item.disciplineName}` }));
  }
  const records = await load(field.source);
  const available = field.source === 'classes' ? records.filter(item => item.isActive) : records;
  return available.map(item => ({ id: item.id, text: field.source === 'students' ? `${item.fullName} · ${item.enrollmentNumber}` : field.source === 'professors' ? item.fullName : field.source === 'disciplines' ? `${item.name} · ${item.code}` : item.name }));
}

async function openEditor(key, id = null, preset = {}) {
  const config = pages[key];
  if (!config || (key === 'grades' ? !canManageGrades() : !isAdmin())) return;
  const existing = id ? state.data[key]?.find(row => row.id === id) : null;
  state.editing = { key, id, preset };
  $('#editorTitle').textContent = `${id ? 'Editar' : 'Novo'} ${config.noun}`;
  $('#saveEditor').textContent = id ? 'Salvar alterações' : key === 'grades' ? 'Lançar nota' : 'Salvar registro';
  $('#editorError').hidden = true;
  const fields = [];
  for (const field of config.fields) {
    const value = existing?.[field.name] ?? preset[field.name] ?? field.default ?? '';
    const full = field.full ? ' full-width' : '';
    let control;
    if (field.type === 'checkbox') control = `<label class="check-field"><input name="${field.name}" type="checkbox" ${value ? 'checked' : ''}><span>${esc(field.label)}</span></label>`;
    else if (field.type === 'select') {
      const options = await choicesFor(field, preset);
      control = `<select name="${field.name}" ${field.required ? 'required' : ''}><option value="">Selecione…</option>${options.map(option => `<option value="${option.id}" ${Number(value) === option.id ? 'selected' : ''}>${esc(option.text)}</option>`).join('')}</select>`;
    } else if (field.type === 'textarea') control = `<textarea name="${field.name}" maxlength="${field.max || ''}">${esc(value)}</textarea>`;
    else control = `<input name="${field.name}" type="${field.type || 'text'}" value="${esc(value)}" ${field.required ? 'required' : ''} ${field.max ? `maxlength="${field.max}"` : ''} ${field.min !== undefined ? `min="${field.min}"` : ''} ${field.max !== undefined && field.type === 'number' ? `max="${field.max}"` : ''} ${field.step ? `step="${field.step}"` : ''} ${field.type === 'number' ? 'inputmode="decimal"' : ''}>`;
    fields.push(`<div class="form-field${full}">${field.type === 'checkbox' ? control : `<label for="field-${field.name}">${esc(field.label)}${field.required ? ' <span aria-hidden="true">*</span>' : ''}</label>${control.replace(`<${field.type === 'textarea' ? 'textarea' : field.type === 'select' ? 'select' : 'input'} `, `<${field.type === 'textarea' ? 'textarea' : field.type === 'select' ? 'select' : 'input'} id="field-${field.name}" `)}${field.hint ? `<small class="field-hint">${esc(field.hint)}</small>` : ''}`}</div>`);
  }
  $('#editorFields').innerHTML = fields.join('');
  $('#editorDialog').showModal();
  $('#editorFields').querySelector('input:not([type=checkbox]),select,textarea')?.focus();
}

async function openGradeForStudent(studentId) {
  try {
    const enrollments = await load('enrollments');
    let options = enrollments.filter(item => item.studentId === studentId);
    if (!isAdmin()) {
      const professorId = Number(state.claims.professorId);
      const ownClassIds = new Set((await load('classes')).filter(item => item.professorId === professorId).map(item => item.id));
      options = options.filter(item => ownClassIds.has(item.schoolClassId));
    }
    if (!options.length) { toast('Este aluno ainda não possui matrícula ativa para receber notas.', 'error'); return; }
    // The grade editor includes all enrollments; the student selection is prefilled with the first current enrollment.
    await openEditor('grades', null, { enrollmentId: options[0].id, enrollmentIds: options.map(item => item.id) });
  } catch (error) { toast(error.message, 'error'); }
}

async function saveEditor(event) {
  event.preventDefault();
  if (!state.editing || state.busy) return;
  const { key, id } = state.editing;
  const config = pages[key];
  const formData = new FormData(event.currentTarget);
  const payload = {};
  for (const field of config.fields) {
    const value = formData.get(field.name);
    if (field.type === 'checkbox') payload[field.name] = formData.has(field.name);
    else if (field.type === 'number' || field.type === 'select') payload[field.name] = value === '' ? null : Number(value);
    else payload[field.name] = value?.toString().trim() ?? '';
  }
  state.busy = true; $('#saveEditor').disabled = true; $('#editorError').hidden = true;
  try {
    await api(`${config.route}${id ? `/${id}` : ''}`, { method: id ? 'PUT' : 'POST', body: payload });
    $('#editorDialog').close(); state.data = {};
    toast(`${config.noun[0].toUpperCase()}${config.noun.slice(1)} ${id ? 'atualizado' : 'cadastrado'} com sucesso.`, 'success');
    await renderPage();
  } catch (error) { $('#editorError').textContent = error.message; $('#editorError').hidden = false; }
  finally { state.busy = false; $('#saveEditor').disabled = false; }
}

async function deleteRecord(key, id) {
  const config = pages[key];
  const row = state.data[key]?.find(item => item.id === id);
  const noun = key === 'enrollments' ? 'matrícula' : config.noun;
  const label = row?.fullName || row?.studentName || row?.name || row?.assessmentName || `${noun} #${id}`;
  if (!window.confirm(`Deseja realmente excluir ${noun} “${label}”?`)) return;
  try { await api(`${config.route}/${id}`, { method: 'DELETE' }); state.data = {}; toast('Registro excluído com sucesso.', 'success'); await renderPage(); }
  catch (error) { toast(error.message, 'error'); }
}

async function showAverage(studentId, name) {
  $('#averageTitle').textContent = 'Resultado do aluno';
  $('#averageContent').innerHTML = '<div class="loading-state">Calculando média…</div>';
  $('#averageDialog').showModal();
  try {
    const result = await api(`/api/students/${studentId}/average`);
    $('#averageTitle').textContent = result.studentName || name;
    const isApproved = result.result === 'Aprovado';
    const outcomeClass = isApproved ? 'badge-approved' : result.result === 'Reprovado' ? 'badge-failed' : 'badge-neutral';
    $('#averageContent').innerHTML = `<p class="average-student">${result.assessmentCount} ${result.assessmentCount === 1 ? 'avaliação registrada' : 'avaliações registradas'} · aprovação a partir de ${Number(result.passingScore).toFixed(1)}</p><div class="average-result"><div class="average-score">${result.averageScore == null ? '—' : Number(result.averageScore).toFixed(2)}<small>Média atual</small></div><span class="badge ${outcomeClass}">${esc(result.result)}</span></div>`;
  } catch (error) { $('#averageContent').innerHTML = `<p class="form-error" role="alert">${esc(error.message)}</p>`; }
}

function toast(message, kind = '') {
  const node = document.createElement('div'); node.className = `toast ${kind === 'error' ? 'is-error' : kind === 'success' ? 'is-success' : ''}`; node.textContent = message;
  $('#toastRegion').append(node); setTimeout(() => node.remove(), 4200);
}

function iconPeople() { return '<svg viewBox="0 0 24 24"><circle cx="9" cy="8" r="3.2"/><path d="M3.5 20a5.5 5.5 0 0 1 11 0m2-9.5a3 3 0 1 0 0-5.9m1 9.1a5 5 0 0 1 3 4.6"/></svg>'; }
function iconPerson() { return '<svg viewBox="0 0 24 24"><circle cx="12" cy="7.5" r="3.4"/><path d="M4.5 20a7.5 7.5 0 0 1 15 0"/></svg>'; }
function iconBook() { return '<svg viewBox="0 0 24 24"><path d="M4 5.5A2.5 2.5 0 0 1 6.5 3H20v16H6.5A2.5 2.5 0 0 0 4 21zm0 0V21m4-13h8m-8 4h8"/></svg>'; }
function iconCalendar() { return '<svg viewBox="0 0 24 24"><rect x="3" y="4" width="18" height="16" rx="2"/><path d="M8 4V2m8 2V2M3 9h18"/></svg>'; }

$('#loginForm').addEventListener('submit', async event => {
  event.preventDefault();
  const form = new FormData(event.currentTarget);
  $('#loginError').hidden = true; $('#loginSubmit').disabled = true;
  try { const result = await api('/api/auth/login', { method: 'POST', body: { email: form.get('email').toString().trim(), password: form.get('password').toString() } }); startApp(result.accessToken); }
  catch (error) { $('#loginError').textContent = error.message; $('#loginError').hidden = false; }
  finally { $('#loginSubmit').disabled = false; }
});

$('#editorForm').addEventListener('submit', saveEditor);
$('#closeEditor').addEventListener('click', () => $('#editorDialog').close());
$('#cancelEditor').addEventListener('click', () => $('#editorDialog').close());
$('#closeAverage').addEventListener('click', () => $('#averageDialog').close());
$('#logoutButton').addEventListener('click', () => logout());
$('#menuToggle').addEventListener('click', event => {
  const expanded = $('#appShell').classList.toggle('menu-open');
  event.currentTarget.setAttribute('aria-expanded', String(expanded));
});
document.addEventListener('keydown', event => { if (event.key === 'Escape') $('#appShell').classList.remove('menu-open'); });

const savedToken = sessionStorage.getItem('academicToken');
if (savedToken) {
  const claims = decodeToken(savedToken);
  if (claims.exp && claims.exp * 1000 > Date.now()) startApp(savedToken);
  else logout(false);
}
