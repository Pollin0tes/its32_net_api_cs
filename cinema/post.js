await fetch('/api/movies', { method:'POST', headers:{'Content-Type':'application/json'}, body: JSON.stringify(payload) });
