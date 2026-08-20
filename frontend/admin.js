// Página administrativa: lista, cria e exclui links via API.
// Sem autenticação — é só para fins didáticos.

const tableBody = document.getElementById("links-table-body");
const form = document.getElementById("new-link-form");
const titleInput = document.getElementById("title");
const urlInput = document.getElementById("url");

async function loadLinks() {
  const response = await fetch("/api/links");
  const links = await response.json();

  if (links.length === 0) {
    tableBody.innerHTML = '<tr><td colspan="6">Nenhum link cadastrado ainda.</td></tr>';
    return;
  }

  tableBody.innerHTML = "";

  for (const link of links) {
    const row = document.createElement("tr");

    row.innerHTML = `
      <td>${link.id}</td>
      <td>${link.title}</td>
      <td class="url-cell">${link.url}</td>
      <td>${link.clickCount}</td>
      <td>${new Date(link.createdAt).toLocaleString("pt-BR")}</td>
      <td></td>
    `;

    const deleteButton = document.createElement("button");
    deleteButton.className = "btn-delete";
    deleteButton.textContent = "Excluir";
    deleteButton.addEventListener("click", () => deleteLink(link.id));

    row.lastElementChild.appendChild(deleteButton);
    tableBody.appendChild(row);
  }
}

async function deleteLink(id) {
  await fetch(`/api/links/${id}`, { method: "DELETE" });
  await loadLinks();
}

form.addEventListener("submit", async (event) => {
  event.preventDefault();

  await fetch("/api/links", {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ title: titleInput.value, url: urlInput.value }),
  });

  titleInput.value = "";
  urlInput.value = "";
  await loadLinks();
});

loadLinks();
