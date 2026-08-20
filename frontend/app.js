// Página pública: busca os links na API e renderiza os botões.
// Todo acesso à API é feito por caminhos relativos (/api/...) porque o
// Nginx, na frente, faz proxy de /api para o container da API.

const linksContainer = document.getElementById("links");
const totalContainer = document.getElementById("total");

async function loadLinks() {
  const response = await fetch("/api/links");
  const links = await response.json();

  if (links.length === 0) {
    linksContainer.innerHTML = '<div class="empty">Nenhum link cadastrado ainda.</div>';
    totalContainer.textContent = "";
    return;
  }

  linksContainer.innerHTML = "";
  let totalClicks = 0;

  for (const link of links) {
    totalClicks += link.clickCount;

    const button = document.createElement("button");
    button.className = "link-button";
    button.textContent = link.title;
    button.addEventListener("click", () => handleClick(link.id));

    linksContainer.appendChild(button);
  }

  totalContainer.innerHTML = `Total: <strong>${totalClicks}</strong> cliques`;
}

async function handleClick(id) {
  const response = await fetch(`/api/links/${id}/click`, { method: "POST" });
  const data = await response.json();
  window.location.href = data.url;
}

loadLinks();
