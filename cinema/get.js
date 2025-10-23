const res = await fetch('/api/movies');
if(res.ok) shows = await res.json();
