const API_URL = "https://localhost:5001/api";

async function loadProiezioni() {
  const res = await fetch(`${API_URL}/Proiezioni`);
  const data = await res.json();
  const tbody = document.querySelector("#proiezioniTable tbody");
  tbody.innerHTML = "";
  data.forEach(p => {
    const tr = document.createElement("tr");
    tr.innerHTML = `
      <td>${p.titolo}</td>
      <td>${new Date(p.orarioInizio).toLocaleString("it-IT")}</td>
      <td>${p.sala}</td>
      <td>${p.genere}</td>
      <td>
        <button class="btn-primary" onclick="acquistaBiglietto('${p.id}')">Acquista</button>
        <button class="btn-secondary" onclick="cancellaProiezione('${p.id}')">Cancella</button>
      </td>
    `;
    tbody.appendChild(tr);
  });
}

async function loadBiglietti() {
  const res = await fetch(`${API_URL}/Biglietti`);
  const data = await res.json();
  const tbody = document.querySelector("#bigliettiTable tbody");
  tbody.innerHTML = "";
  data.forEach(b => {
    const tr = document.createElement("tr");
    tr.innerHTML = `
      <td>${b.id}</td>
      <td>${b.proiezione ? b.proiezione.titolo : "?"}</td>
      <td>Fila ${b.fila}, Posto ${b.numero}</td>
      <td>€${b.costo.toFixed(2)}</td>
      <td><button class="btn-secondary" onclick="cancellaBiglietto('${b.id}')">Annulla</button></td>
    `;
    tbody.appendChild(tr);
  });
}

async function acquistaBiglietto(proiezioneId) {
  const body = {
    fila: Math.floor(Math.random()*5)+1,
    numero: Math.floor(Math.random()*10)+1,
    costo: 8.5,
    proiezioneId: proiezioneId
  };
  await fetch(`${API_URL}/Biglietti`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(body)
  });
  loadBiglietti();
}

async function cancellaBiglietto(id) {
  await fetch(`${API_URL}/Biglietti/${id}`, { method: "DELETE" });
  loadBiglietti();
}

async function cancellaProiezione(id) {
  await fetch(`${API_URL}/Proiezioni/${id}`, { method: "DELETE" });
  loadProiezioni();
  loadBiglietti();
}

// Modal
function showAddForm() {
  document.getElementById("modal").style.display = "flex";
}
function hideAddForm() {
  document.getElementById("modal").style.display = "none";
}

document.getElementByI
