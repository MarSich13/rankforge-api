const state = {
  accessToken: localStorage.getItem("rankforge.accessToken"),
  refreshToken: localStorage.getItem("rankforge.refreshToken"),
  games: [],
  programs: [],
  lessons: [],
  coaches: []
};

const elements = {
  sessionState: document.querySelector("#session-state"),
  statusMessage: document.querySelector("#status-message"),
  apiUrl: document.querySelector("#api-url"),
  gamesList: document.querySelector("#games-list"),
  programsList: document.querySelector("#programs-list"),
  lessonsList: document.querySelector("#lessons-list")
};

document.querySelector("#login-form").addEventListener("submit", login);
document.querySelector("#logout").addEventListener("click", logout);
document.querySelector("#reload-all").addEventListener("click", () => loadAll().catch(handleError));
document.querySelector("#game-form").addEventListener("submit", saveGame);
document.querySelector("#program-form").addEventListener("submit", saveProgram);
document.querySelector("#lesson-form").addEventListener("submit", saveLesson);
document.querySelectorAll("[data-reset]").forEach(button => {
  button.addEventListener("click", () => resetForm(button.dataset.reset));
});

boot();

async function boot() {
  updateSessionState();
  if (state.accessToken) {
    await loadAll().catch(handleError);
  } else {
    renderAll();
  }
}

async function login(event) {
  event.preventDefault();
  const response = await fetch(`${apiUrl()}/api/v1/auth/login`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({
      email: document.querySelector("#email").value,
      password: document.querySelector("#password").value
    })
  });

  if (!response.ok) {
    throw new Error("Login failed. Use an administrator account for the CRUD client.");
  }

  const data = await response.json();
  persistTokens(data);
  setStatus("Signed in. Loading reference data and entity lists.");
  updateSessionState(data.user);
  await loadAll();
}

function logout() {
  state.accessToken = null;
  state.refreshToken = null;
  localStorage.removeItem("rankforge.accessToken");
  localStorage.removeItem("rankforge.refreshToken");
  state.games = [];
  state.programs = [];
  state.lessons = [];
  state.coaches = [];
  updateSessionState();
  renderAll();
  resetForm("game");
  resetForm("program");
  resetForm("lesson");
  setStatus("Signed out.");
}

async function loadAll() {
  if (!state.accessToken) {
    setStatus("Login first to use the client.");
    return;
  }

  const [games, coaches, programs, lessons] = await Promise.all([
    api("/api/v1/games"),
    api(`/api/v1/users?role=${encodeURIComponent("Coach")}`),
    api("/api/v1/coachingprograms"),
    api("/api/v1/lessons")
  ]);

  state.games = games;
  state.coaches = coaches;
  state.programs = programs;
  state.lessons = lessons;
  populateSelects();
  renderAll();
  setStatus("Data refreshed from the backend API.");
}

async function saveGame(event) {
  event.preventDefault();
  const id = document.querySelector("#game-id").value;
  const payload = {
    slug: document.querySelector("#game-slug").value.trim(),
    name: {
      en: document.querySelector("#game-name-en").value.trim(),
      et: document.querySelector("#game-name-et").value.trim(),
      ru: document.querySelector("#game-name-ru").value.trim()
    }
  };

  await api(id ? `/api/v1/games/${id}` : "/api/v1/games", {
    method: id ? "PUT" : "POST",
    body: payload
  });

  resetForm("game");
  await loadAll();
  setStatus(id ? "Game updated." : "Game created.");
}

async function saveProgram(event) {
  event.preventDefault();
  const id = document.querySelector("#program-id").value;
  const payload = {
    gameId: document.querySelector("#program-game").value,
    coachId: document.querySelector("#program-coach").value,
    title: {
      en: document.querySelector("#program-title-en").value.trim(),
      et: document.querySelector("#program-title-et").value.trim(),
      ru: document.querySelector("#program-title-ru").value.trim()
    },
    description: document.querySelector("#program-description").value.trim(),
    level: document.querySelector("#program-level").value,
    price: Number(document.querySelector("#program-price").value)
  };

  await api(id ? `/api/v1/coachingprograms/${id}` : "/api/v1/coachingprograms", {
    method: id ? "PUT" : "POST",
    body: payload
  });

  resetForm("program");
  await loadAll();
  setStatus(id ? "Program updated." : "Program created.");
}

async function saveLesson(event) {
  event.preventDefault();
  const id = document.querySelector("#lesson-id").value;
  const scheduled = document.querySelector("#lesson-scheduled").value;
  const payload = {
    coachingProgramId: document.querySelector("#lesson-program").value,
    title: {
      en: document.querySelector("#lesson-title-en").value.trim(),
      et: document.querySelector("#lesson-title-et").value.trim(),
      ru: document.querySelector("#lesson-title-ru").value.trim()
    },
    content: document.querySelector("#lesson-content").value.trim(),
    scheduledAtUtc: scheduled ? new Date(scheduled).toISOString() : null
  };

  await api(id ? `/api/v1/lessons/${id}` : "/api/v1/lessons", {
    method: id ? "PUT" : "POST",
    body: payload
  });

  resetForm("lesson");
  await loadAll();
  setStatus(id ? "Lesson updated." : "Lesson created.");
}

function renderAll() {
  renderGames();
  renderPrograms();
  renderLessons();
}

function renderGames() {
  elements.gamesList.innerHTML = "";
  state.games.forEach(game => {
    const item = createItem(
      game.name,
      [
        `Slug: ${game.slug}`,
        `Id: ${game.id}`
      ],
      () => fillGameForm(game),
      () => destroy(`/api/v1/games/${game.id}`, "Game deleted.")
    );
    elements.gamesList.append(item);
  });
}

function renderPrograms() {
  elements.programsList.innerHTML = "";
  state.programs.forEach(program => {
    const item = createItem(
      program.title,
      [
        `Game: ${program.game}`,
        `Coach: ${program.coach}`,
        `Level: ${program.level}`,
        `Price: ${program.price}`,
        program.description
      ],
      () => fillProgramForm(program),
      () => destroy(`/api/v1/coachingprograms/${program.id}`, "Program deleted.")
    );
    elements.programsList.append(item);
  });
}

function renderLessons() {
  elements.lessonsList.innerHTML = "";
  state.lessons.forEach(lesson => {
    const item = createItem(
      lesson.title,
      [
        `Program: ${lesson.program}`,
        lesson.scheduledAtUtc ? `Scheduled: ${new Date(lesson.scheduledAtUtc).toLocaleString()}` : "Scheduled: not set",
        lesson.content
      ],
      () => fillLessonForm(lesson),
      () => destroy(`/api/v1/lessons/${lesson.id}`, "Lesson deleted.")
    );
    elements.lessonsList.append(item);
  });
}

function createItem(title, lines, onEdit, onDelete) {
  const article = document.createElement("article");
  article.className = "item";

  const heading = document.createElement("h3");
  heading.textContent = title;
  article.append(heading);

  lines.forEach(line => {
    const paragraph = document.createElement("p");
    paragraph.textContent = line;
    article.append(paragraph);
  });

  const actions = document.createElement("div");
  actions.className = "button-row";

  const editButton = document.createElement("button");
  editButton.type = "button";
  editButton.textContent = "Edit";
  editButton.className = "ghost";
  editButton.addEventListener("click", onEdit);
  actions.append(editButton);

  const deleteButton = document.createElement("button");
  deleteButton.type = "button";
  deleteButton.textContent = "Delete";
  deleteButton.className = "secondary";
  deleteButton.addEventListener("click", onDelete);
  actions.append(deleteButton);

  article.append(actions);
  return article;
}

async function destroy(path, message) {
  await api(path, { method: "DELETE" });
  await loadAll();
  setStatus(message);
}

function populateSelects() {
  fillSelect(
    document.querySelector("#program-game"),
    state.games.map(game => ({ value: game.id, label: game.name }))
  );

  fillSelect(
    document.querySelector("#program-coach"),
    state.coaches.map(coach => ({ value: coach.id, label: `${coach.displayName} (${coach.email})` }))
  );

  fillSelect(
    document.querySelector("#lesson-program"),
    state.programs.map(program => ({ value: program.id, label: program.title }))
  );
}

function fillSelect(select, options) {
  const currentValue = select.value;
  select.innerHTML = "";
  options.forEach(option => {
    const element = document.createElement("option");
    element.value = option.value;
    element.textContent = option.label;
    if (option.value === currentValue) {
      element.selected = true;
    }
    select.append(element);
  });
}

async function fillGameForm(game) {
  const details = await api(`/api/v1/games/${game.id}`);
  document.querySelector("#game-id").value = details.id;
  document.querySelector("#game-slug").value = details.slug;
  document.querySelector("#game-name-en").value = details.name.en;
  document.querySelector("#game-name-et").value = details.name.et;
  document.querySelector("#game-name-ru").value = details.name.ru;
  setStatus(`Editing game ${details.slug}.`);
}

async function fillProgramForm(program) {
  const details = await api(`/api/v1/coachingprograms/${program.id}`);
  document.querySelector("#program-id").value = details.id;
  document.querySelector("#program-game").value = details.gameId;
  document.querySelector("#program-coach").value = details.coachId;
  document.querySelector("#program-title-en").value = details.title.en;
  document.querySelector("#program-title-et").value = details.title.et;
  document.querySelector("#program-title-ru").value = details.title.ru;
  document.querySelector("#program-description").value = details.description;
  document.querySelector("#program-level").value = details.level;
  document.querySelector("#program-price").value = details.price;
  setStatus(`Editing program ${details.title.en}.`);
}

async function fillLessonForm(lesson) {
  const details = await api(`/api/v1/lessons/${lesson.id}`);
  document.querySelector("#lesson-id").value = details.id;
  document.querySelector("#lesson-program").value = details.coachingProgramId;
  document.querySelector("#lesson-title-en").value = details.title.en;
  document.querySelector("#lesson-title-et").value = details.title.et;
  document.querySelector("#lesson-title-ru").value = details.title.ru;
  document.querySelector("#lesson-scheduled").value = details.scheduledAtUtc ? toLocalInput(details.scheduledAtUtc) : "";
  document.querySelector("#lesson-content").value = details.content;
  setStatus(`Editing lesson ${details.title.en}.`);
}

function resetForm(kind) {
  const form = document.querySelector(`#${kind}-form`);
  form.reset();
  document.querySelector(`#${kind}-id`).value = "";
  populateSelects();
}

async function api(path, options = {}) {
  const request = buildRequest(options);
  let response = await fetch(`${apiUrl()}${path}`, request);

  if (response.status === 401 && state.refreshToken) {
    await refresh();
    response = await fetch(`${apiUrl()}${path}`, buildRequest(options));
  }

  if (!response.ok) {
    const errorText = await response.text();
    throw new Error(errorText || `Request failed with ${response.status}.`);
  }

  if (response.status === 204) {
    return null;
  }

  return response.json();
}

function buildRequest(options) {
  const request = {
    method: options.method ?? "GET",
    headers: {
      ...authHeaders()
    }
  };

  if (options.body !== undefined) {
    request.headers["Content-Type"] = "application/json";
    request.body = JSON.stringify(options.body);
  }

  return request;
}

async function refresh() {
  const response = await fetch(`${apiUrl()}/api/v1/auth/refresh`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ refreshToken: state.refreshToken })
  });

  if (!response.ok) {
    logout();
    throw new Error("Refresh token expired. Please login again.");
  }

  const data = await response.json();
  persistTokens(data);
  updateSessionState(data.user);
}

function persistTokens(data) {
  state.accessToken = data.accessToken;
  state.refreshToken = data.refreshToken;
  localStorage.setItem("rankforge.accessToken", state.accessToken);
  localStorage.setItem("rankforge.refreshToken", state.refreshToken);
}

function authHeaders() {
  return state.accessToken ? { Authorization: `Bearer ${state.accessToken}` } : {};
}

function apiUrl() {
  return (elements.apiUrl.value || window.location.origin).replace(/\/$/, "");
}

function setStatus(message) {
  elements.statusMessage.textContent = message;
}

function updateSessionState(user) {
  elements.sessionState.textContent = state.accessToken
    ? `Signed in${user ? ` as ${user.displayName} (${user.role})` : ""}`
    : "Signed out";
}

function toLocalInput(value) {
  const date = new Date(value);
  const offset = date.getTimezoneOffset();
  return new Date(date.getTime() - offset * 60000).toISOString().slice(0, 16);
}

function handleError(error) {
  setStatus(error.message);
  console.error(error);
}
