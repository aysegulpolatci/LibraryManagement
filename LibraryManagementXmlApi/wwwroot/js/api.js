const Api = (() => {
  const headers = () => ({
    Accept: 'application/json',
    'Content-Type': 'application/json'
  });

  const parse = async (res) => {
    const text = await res.text();
    if (!res.ok) {
      try { throw JSON.parse(text); } catch { throw { message: text || res.statusText }; }
    }
    return text ? JSON.parse(text) : null;
  };

  const normalizeList = (data, key) => {
    if (Array.isArray(data)) return data;
    if (data?.[key]) return data[key];
    return [];
  };

  return {
    async getBooks(params = {}) {
      const qs = new URLSearchParams(params).toString();
      const res = await fetch(`/api/v1/books${qs ? '?' + qs : ''}`, { headers: headers() });
      const data = await parse(res);
      return normalizeList(data, 'books');
    },

    async createBook(book) {
      const res = await fetch('/api/v1/books', { method: 'POST', headers: headers(), body: JSON.stringify(book) });
      return parse(res);
    },

    async updateBook(id, book) {
      const res = await fetch(`/api/v1/books/${id}`, { method: 'PUT', headers: headers(), body: JSON.stringify(book) });
      return parse(res);
    },

    async deleteBook(id) {
      const res = await fetch(`/api/v1/books/${id}`, { method: 'DELETE', headers: headers() });
      if (!res.ok) return parse(res);
    },

    async getMembers() {
      const res = await fetch('/api/v1/members', { headers: headers() });
      const data = await parse(res);
      return normalizeList(data, 'members');
    },

    async createMember(member) {
      const res = await fetch('/api/v1/members', { method: 'POST', headers: headers(), body: JSON.stringify(member) });
      return parse(res);
    },

    async updateMember(id, member) {
      const res = await fetch(`/api/v1/members/${id}`, { method: 'PUT', headers: headers(), body: JSON.stringify(member) });
      return parse(res);
    },

    async deleteMember(id) {
      const res = await fetch(`/api/v1/members/${id}`, { method: 'DELETE', headers: headers() });
      if (!res.ok) return parse(res);
    },

    async getBorrows() {
      const res = await fetch('/api/v1/borrows', { headers: headers() });
      const data = await parse(res);
      return normalizeList(data, 'borrows');
    },

    async createBorrow(borrow) {
      const res = await fetch('/api/v1/borrows', { method: 'POST', headers: headers(), body: JSON.stringify(borrow) });
      return parse(res);
    },

    async deleteBorrow(id) {
      const res = await fetch(`/api/v1/borrows/${id}`, { method: 'DELETE', headers: headers() });
      if (!res.ok) return parse(res);
    }
  };
})();
