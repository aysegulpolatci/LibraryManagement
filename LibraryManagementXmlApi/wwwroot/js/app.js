(() => {
  const state = { books: [], members: [], borrows: [], section: 'dashboard' };

  const categoryColors = {
    Programming: '#6366f1',
    Computers: '#6366f1',
    'Computer science': '#06b6d4',
    'Software Engineering': '#8b5cf6',
    Fiction: '#f472b6',
    Science: '#34d399',
    default: '#64748b'
  };

  const sectionMeta = {
    dashboard: { title: 'Dashboard', subtitle: 'Welcome to the library management panel' },
    books: { title: 'Books', subtitle: 'Book catalog and management' },
    members: { title: 'Members', subtitle: 'Library member management' },
    borrows: { title: 'Borrows', subtitle: 'Borrow and return records' }
  };

  const $ = (s) => document.querySelector(s);
  const $$ = (s) => document.querySelectorAll(s);

  function toast(message, type = 'info') {
    const el = document.createElement('div');
    el.className = `toast ${type}`;
    el.innerHTML = `<span class="toast-message">${message}</span>`;
    $('#toastContainer').appendChild(el);
    setTimeout(() => el.remove(), 3500);
  }

  function catColor(cat) {
    return categoryColors[cat] || categoryColors.default;
  }

  function initials(title) {
    return title.split(' ').slice(0, 2).map(w => w[0]).join('').toUpperCase();
  }

  function escapeHtml(str) {
    const d = document.createElement('div');
    d.textContent = str;
    return d.innerHTML;
  }

  function navigate(section) {
    state.section = section;
    $$('.nav-item').forEach(n => n.classList.toggle('active', n.dataset.section === section));
    $$('.section').forEach(s => s.classList.toggle('active', s.id === `section-${section}`));
    const meta = sectionMeta[section];
    $('#pageTitle').textContent = meta.title;
    $('#pageSubtitle').textContent = meta.subtitle;
    $('#sidebar').classList.remove('open');
    loadSection(section);
  }

  async function loadSection(section) {
    try {
      switch (section) {
        case 'dashboard': await renderDashboard(); break;
        case 'books': await renderBooks(); break;
        case 'members': await renderMembers(); break;
        case 'borrows': await renderBorrows(); break;
      }
    } catch (e) {
      toast(e.message || 'Failed to load data', 'error');
    }
  }

  async function loadAll() {
    const [books, members, borrows] = await Promise.all([
      Api.getBooks(), Api.getMembers(), Api.getBorrows()
    ]);
    state.books = books;
    state.members = members;
    state.borrows = borrows;
  }

  async function renderDashboard() {
    await loadAll();

    const categories = {};
    state.books.forEach(b => { categories[b.category] = (categories[b.category] || 0) + 1; });
    const maxCat = Math.max(...Object.values(categories), 1);
    const bookMap = Object.fromEntries(state.books.map(b => [b.id, b.title]));
    const memberMap = Object.fromEntries(state.members.map(m => [m.id, m.name]));

    $('#statsGrid').innerHTML = [
      { label: 'Total Books', value: state.books.length, color: '#6366f1', icon: 'M4 19.5A2.5 2.5 0 0 1 6.5 17H20 M6.5 2H20v20H6.5A2.5 2.5 0 0 1 4 19.5v-15A2.5 2.5 0 0 1 6.5 2z' },
      { label: 'Members', value: state.members.length, color: '#22d3ee', icon: 'M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2 M9 7a4 4 0 1 0 0-8 4 4 0 0 0 0 8z M22 21v-2a4 4 0 0 0-3-3.87 M16 3.13a4 4 0 0 1 0 7.75' },
      { label: 'Borrow Records', value: state.borrows.length, color: '#a78bfa', icon: 'M16 3h5v5 M8 3H3v5 M12 22v-8.3a4 4 0 0 0-1.172-2.828L3 3' },
      { label: 'Categories', value: Object.keys(categories).length, color: '#10b981', icon: 'M12 2l3.09 6.26L22 9.27l-5 4.87 1.18 6.88L12 17.77l-6.18 3.25L7 14.14 2 9.27l6.91-1.01L12 2z' }
    ].map(s => `
      <div class="stat-card" style="--stat-color:${s.color}">
        <div class="stat-icon"><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="${s.icon}"/></svg></div>
        <div class="stat-value">${s.value}</div>
        <div class="stat-label">${s.label}</div>
      </div>
    `).join('');

    const recent = [...state.books].sort((a, b) => b.id - a.id).slice(0, 5);
    $('#recentBooks').innerHTML = recent.map(b => `
      <div class="recent-item">
        <div class="recent-cover" style="background:linear-gradient(145deg,${catColor(b.category)},#1e1b4b)">${initials(b.title)}</div>
        <div class="recent-info">
          <strong>${escapeHtml(b.title)}</strong>
          <span>${escapeHtml(b.author)} · ${b.year}</span>
        </div>
        <span class="book-category" style="--cat-color:${catColor(b.category)}">${escapeHtml(b.category)}</span>
      </div>
    `).join('') || '<div class="empty-state">No books yet</div>';

    $('#categoryChart').innerHTML = Object.entries(categories)
      .sort((a, b) => b[1] - a[1])
      .slice(0, 8)
      .map(([name, count]) => `
        <div class="category-bar">
          <span class="category-name">${escapeHtml(name)}</span>
          <div class="category-track"><div class="category-fill" style="width:${(count / maxCat) * 100}%"></div></div>
          <span class="category-count">${count}</span>
        </div>
      `).join('');

    const recentBorrows = [...state.borrows]
      .sort((a, b) => new Date(b.borrowDate) - new Date(a.borrowDate))
      .slice(0, 6);

    $('#recentBorrows').innerHTML = recentBorrows.length ? `
      <div class="table-wrap">
        <table class="data-table">
          <thead><tr><th>Book</th><th>Member</th><th>Date</th></tr></thead>
          <tbody>
            ${recentBorrows.map(b => `
              <tr>
                <td>${escapeHtml(bookMap[b.bookId] || `Book #${b.bookId}`)}</td>
                <td>${escapeHtml(memberMap[b.memberId] || `Member #${b.memberId}`)}</td>
                <td>${new Date(b.borrowDate).toLocaleDateString('en-US')}</td>
              </tr>
            `).join('')}
          </tbody>
        </table>
      </div>
    ` : '<div class="empty-state">No borrow records yet</div>';
  }

  async function renderBooks() {
    const category = $('#bookCategoryFilter').value;
    const sort = $('#bookSort').value;
    const search = $('#bookSearch').value.toLowerCase();

    const params = {};
    if (category) params.category = category;
    if (sort) params.sort = sort;

    state.books = await Api.getBooks(params);

    const cats = [...new Set(state.books.map(b => b.category))].sort();
    const filterEl = $('#bookCategoryFilter');
    const current = filterEl.value;
    filterEl.innerHTML = '<option value="">All Categories</option>' +
      cats.map(c => `<option value="${escapeHtml(c)}" ${c === current ? 'selected' : ''}>${escapeHtml(c)}</option>`).join('');

    const filtered = search
      ? state.books.filter(b => b.title.toLowerCase().includes(search) || b.author.toLowerCase().includes(search))
      : state.books;

    $('#booksGrid').innerHTML = filtered.length ? filtered.map(b => `
      <article class="book-card">
        <div class="book-card-accent" style="--cat-color:${catColor(b.category)}"></div>
        <div class="book-card-body">
          <div class="book-year">#${b.id} · ${b.year}</div>
          <h3 class="book-title">${escapeHtml(b.title)}</h3>
          <p class="book-author">${escapeHtml(b.author)}</p>
          <span class="book-category" style="--cat-color:${catColor(b.category)}">${escapeHtml(b.category)}</span>
          <div class="book-actions">
            <button class="btn btn-secondary btn-sm" onclick="App.editBook(${b.id})">Edit</button>
            <button class="btn btn-danger btn-sm" onclick="App.deleteBook(${b.id})">Delete</button>
          </div>
        </div>
      </article>
    `).join('') : '<div class="empty-state" style="grid-column:1/-1">No books found</div>';
  }

  async function renderMembers() {
    state.members = await Api.getMembers();
    const search = ($('#memberSearch').value || '').toLowerCase();
    const filtered = search
      ? state.members.filter(m => m.name.toLowerCase().includes(search) || m.email.toLowerCase().includes(search))
      : state.members;

    $('#membersTable tbody').innerHTML = filtered.map(m => `
      <tr>
        <td><code>${m.id}</code></td>
        <td><strong>${escapeHtml(m.name)}</strong></td>
        <td>${escapeHtml(m.email)}</td>
        <td class="table-actions">
          <button class="btn btn-secondary btn-sm" onclick="App.editMember(${m.id})">Edit</button>
          <button class="btn btn-danger btn-sm" onclick="App.deleteMember(${m.id})">Delete</button>
        </td>
      </tr>
    `).join('') || '<tr><td colspan="4" class="empty-state">No members found</td></tr>';
  }

  async function renderBorrows() {
    await loadAll();
    const bookMap = Object.fromEntries(state.books.map(b => [b.id, b.title]));
    const memberMap = Object.fromEntries(state.members.map(m => [m.id, m.name]));

    $('#borrowsTable tbody').innerHTML = state.borrows.map(b => `
      <tr>
        <td><code>${b.id}</code></td>
        <td>${escapeHtml(bookMap[b.bookId] || `Book #${b.bookId}`)}</td>
        <td>${escapeHtml(memberMap[b.memberId] || `Member #${b.memberId}`)}</td>
        <td>${new Date(b.borrowDate).toLocaleDateString('en-US')}</td>
        <td class="table-actions">
          <button class="btn btn-danger btn-sm" onclick="App.deleteBorrow(${b.id})">Delete</button>
        </td>
      </tr>
    `).join('') || '<tr><td colspan="5" class="empty-state">No borrow records</td></tr>';
  }

  function openModal(title, fields, onSubmit) {
    $('#modalTitle').textContent = title;
    $('#modalForm').innerHTML = fields;
    $('#modalOverlay').classList.add('open');

    $('#modalForm').onsubmit = async (e) => {
      e.preventDefault();
      const fd = new FormData(e.target);
      const data = Object.fromEntries(fd.entries());
      for (const k of Object.keys(data)) {
        if (['id', 'bookId', 'memberId', 'year'].includes(k)) data[k] = parseInt(data[k], 10);
      }
      try {
        await onSubmit(data);
        closeModal();
        toast('Record saved successfully', 'success');
        loadSection(state.section);
      } catch (err) {
        toast(err.message || 'Operation failed', 'error');
      }
    };
  }

  function closeModal() {
    $('#modalOverlay').classList.remove('open');
    $('#modalForm').onsubmit = null;
  }

  const App = {
    editBook(id) {
      const b = state.books.find(x => x.id === id);
      if (!b) return;
      openModal('Edit Book', `
        <input type="hidden" name="id" value="${b.id}" />
        <div class="form-group"><label>Title</label><input name="title" value="${escapeHtml(b.title)}" required /></div>
        <div class="form-group"><label>Author</label><input name="author" value="${escapeHtml(b.author)}" required /></div>
        <div class="form-group"><label>Year</label><input name="year" type="number" value="${b.year}" required /></div>
        <div class="form-group"><label>Category</label><input name="category" value="${escapeHtml(b.category)}" required /></div>
      `, (d) => Api.updateBook(id, d));
    },

    async deleteBook(id) {
      if (!confirm('Are you sure you want to delete this book?')) return;
      try {
        await Api.deleteBook(id);
        toast('Book deleted', 'success');
        renderBooks();
      } catch (e) { toast(e.message, 'error'); }
    },

    editMember(id) {
      const m = state.members.find(x => x.id === id);
      if (!m) return;
      openModal('Edit Member', `
        <div class="form-group"><label>Full Name</label><input name="name" value="${escapeHtml(m.name)}" required /></div>
        <div class="form-group"><label>Email</label><input name="email" type="email" value="${escapeHtml(m.email)}" required /></div>
      `, (d) => Api.updateMember(id, d));
    },

    async deleteMember(id) {
      if (!confirm('Are you sure you want to delete this member?')) return;
      try {
        await Api.deleteMember(id);
        toast('Member deleted', 'success');
        renderMembers();
      } catch (e) { toast(e.message, 'error'); }
    },

    async deleteBorrow(id) {
      if (!confirm('Are you sure you want to delete this borrow record?')) return;
      try {
        await Api.deleteBorrow(id);
        toast('Borrow record deleted', 'success');
        renderBorrows();
      } catch (e) { toast(e.message, 'error'); }
    }
  };

  window.App = App;

  function init() {
    $$('.nav-item').forEach(btn => btn.addEventListener('click', () => navigate(btn.dataset.section)));

    $('#menuToggle').addEventListener('click', () => $('#sidebar').classList.toggle('open'));
    $('#modalClose').addEventListener('click', closeModal);
    $('#modalCancel').addEventListener('click', closeModal);
    $('#modalOverlay').addEventListener('click', (e) => { if (e.target === e.currentTarget) closeModal(); });

    $('#refreshBtn').addEventListener('click', () => {
      loadSection(state.section);
      toast('Data refreshed', 'info');
    });

    $('#bookSearch').addEventListener('input', debounce(renderBooks, 300));
    $('#bookCategoryFilter').addEventListener('change', renderBooks);
    $('#bookSort').addEventListener('change', renderBooks);
    $('#memberSearch').addEventListener('input', debounce(renderMembers, 300));

    $('#addBookBtn').addEventListener('click', () => openModal('New Book', `
      <div class="form-group"><label>Title</label><input name="title" required /></div>
      <div class="form-group"><label>Author</label><input name="author" required /></div>
      <div class="form-group"><label>Year</label><input name="year" type="number" value="2024" required /></div>
      <div class="form-group"><label>Category</label><input name="category" value="Programming" required /></div>
    `, (d) => Api.createBook(d)));

    $('#addMemberBtn').addEventListener('click', () => openModal('New Member', `
      <div class="form-group"><label>Full Name</label><input name="name" required /></div>
      <div class="form-group"><label>Email</label><input name="email" type="email" required /></div>
    `, (d) => Api.createMember(d)));

    $('#addBorrowBtn').addEventListener('click', async () => {
      await loadAll();
      const bookOpts = state.books.map(b => `<option value="${b.id}">${escapeHtml(b.title)}</option>`).join('');
      const memberOpts = state.members.map(m => `<option value="${m.id}">${escapeHtml(m.name)}</option>`).join('');
      openModal('New Borrow', `
        <div class="form-group"><label>Book</label><select name="bookId" required>${bookOpts}</select></div>
        <div class="form-group"><label>Member</label><select name="memberId" required>${memberOpts}</select></div>
        <div class="form-group"><label>Date</label><input name="borrowDate" type="date" value="${new Date().toISOString().slice(0, 10)}" required /></div>
      `, (d) => Api.createBorrow(d));
    });

    navigate('dashboard');
  }

  function debounce(fn, ms) {
    let t;
    return (...args) => { clearTimeout(t); t = setTimeout(() => fn(...args), ms); };
  }

  document.addEventListener('DOMContentLoaded', init);
})();
