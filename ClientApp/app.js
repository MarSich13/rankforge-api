const state = {
  accessToken: localStorage.getItem("rankforge.accessToken"),
  refreshToken: localStorage.getItem("rankforge.refreshToken")
};

const apiUrl = () => document.querySelector("#api-url").value.replace(/\/$/, "");

document.querySelector("#login-form").addEventListener("submit", async event => {
  event.preventDefault();
  const response = await fetch(`${apiUrl()}/api/v1/auth/login`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({
      email: document.querySelector("#email").value,
      password: document.querySelector("#password").value
    })
  });
  const data = await response.json();
  state.accessToken = data.accessToken;
  state.refreshToken = data.refreshToken;
  localStorage.setItem("rankforge.accessToken", state.accessToken);
  localStorage.setItem("rankforge.refreshToken", state.refreshToken);
});

document.querySelector("#logout").addEventListener("click", () => {
  state.accessToken = null;
  state.refreshToken = null;
  localStorage.clear();
});

document.querySelectorAll("[data-load]").forEach(button => {
  button.addEventListener("click", async () => {
    const kind = button.dataset.load;
    const path = {
      games: "/api/v1/games",
      tasks: "/api/v1/trainingtasks",
      submissions: "/api/v1/gameplaysubmissions"
    }[kind];
    const data = await api(path);
    document.querySelector(`#${kind}`).textContent = JSON.stringify(data, null, 2);
  });
});

async function api(path) {
  let response = await fetch(`${apiUrl()}${path}`, { headers: authHeaders() });
  if (response.status === 401 && state.refreshToken) {
    await refresh();
    response = await fetch(`${apiUrl()}${path}`, { headers: authHeaders() });
  }
  return response.json();
}

async function refresh() {
  const response = await fetch(`${apiUrl()}/api/v1/auth/refresh`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ refreshToken: state.refreshToken })
  });
  const data = await response.json();
  state.accessToken = data.accessToken;
  state.refreshToken = data.refreshToken;
  localStorage.setItem("rankforge.accessToken", state.accessToken);
  localStorage.setItem("rankforge.refreshToken", state.refreshToken);
}

function authHeaders() {
  return state.accessToken ? { Authorization: `Bearer ${state.accessToken}` } : {};
}
