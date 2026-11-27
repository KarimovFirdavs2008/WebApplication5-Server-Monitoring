
const API = "/api/Telnet";

function getToken() {
    return localStorage.getItem("token");
}

function isAdmin() {
    return localStorage.getItem("role") === "Admin";
}

async function apiRequest(url, options = {}) {
    const token = getToken();

    const response = await fetch(API + url, {
        ...options,
        headers: {
            "Content-Type": "application/json",
            ...(token ? { "Authorization": `Bearer ${token}` } : {}),
            ...options.headers
        }
    });

    const text = await response.text();
    let data = {};

    if (text) {
        try {
            data = JSON.parse(text);
        } catch {
            data = { message: text };
        }
    }

    if (response.status === 401) {
        alert("Необходимо войти в систему.");
        window.location.href = "index.html";
        throw new Error("Необходима авторизация.");
    }

    if (response.status === 403) {
        throw new Error("У вас нет прав для выполнения этого действия.");
    }

    if (!response.ok) {
        throw new Error(data.message || `Ошибка сервера: ${response.status}`);
    }

    return data;
}

function showMessage(message, isError = false) {
    const element = document.getElementById("message");

    if (!element) return;

    element.textContent = message;
    element.className = isError ? "message error" : "message";
}

function formatDate(date) {
    if (!date) return "Ещё не проверялся";

    const value = new Date(date);

    if (isNaN(value.getTime())) return "Нет данных";

    return value.toLocaleString("ru-RU");
}

async function loadHosts() {
    try {
        const hosts = await apiRequest("");
        renderHosts(Array.isArray(hosts) ? hosts : []);
    } catch (error) {
        showMessage(error.message, true);
        console.error("Ошибка загрузки серверов:", error);
    }
}

function renderHosts(hosts) {
    const table = document.getElementById("telnetTable");
    if (!table) return;

    table.replaceChildren();

    if (hosts.length === 0) {
        const tr = document.createElement("tr");
        const td = document.createElement("td");

        td.colSpan = isAdmin() ? 8 : 7;
        td.className = "empty";
        td.textContent = "Telnet-серверы пока не добавлены.";

        tr.appendChild(td);
        table.appendChild(tr);
        return;
    }

    hosts.forEach(host => {
        const tr = document.createElement("tr");

        const idTd = document.createElement("td");
        idTd.textContent = host.id;

        const nameTd = document.createElement("td");
        nameTd.textContent = host.name;

        const addressTd = document.createElement("td");
        addressTd.textContent = `${host.hostAddress}:${host.port}`;

        const statusTd = document.createElement("td");
        statusTd.textContent = host.lastStatus || "Не проверялся";
        statusTd.className = host.isActive ? "active" : "inactive";

        const enabledTd = document.createElement("td");
        enabledTd.textContent = host.isEnabled ? "Да" : "Нет";
        enabledTd.className = host.isEnabled ? "active" : "inactive";

        const responseTd = document.createElement("td");
        responseTd.textContent = host.lastResponseTimeMs != null
            ? `${host.lastResponseTimeMs} мс`
            : "—";

        const dateTd = document.createElement("td");
        dateTd.textContent = formatDate(host.lastCheckedAt);

        tr.append(
            idTd,
            nameTd,
            addressTd,
            statusTd,
            enabledTd,
            responseTd,
            dateTd
        );

        if (isAdmin()) {
            const actionTd = document.createElement("td");
            const actions = document.createElement("div");
            actions.className = "actions";

            const checkButton = document.createElement("button");
            checkButton.textContent = "Проверить";
            checkButton.className = "check-button";
            checkButton.disabled = !host.isEnabled;

            checkButton.addEventListener("click", () => {
                checkHost(host.id);
            });

            const toggleButton = document.createElement("button");
            toggleButton.textContent = host.isEnabled
                ? "Отключить"
                : "Включить";

            toggleButton.className = host.isEnabled
                ? "toggle-button"
                : "enable-button";

            toggleButton.addEventListener("click", () => {
                toggleHost(host.id, host.isEnabled);
            });

            const deleteButton = document.createElement("button");
            deleteButton.textContent = "Удалить";
            deleteButton.className = "delete-button";

            deleteButton.addEventListener("click", () => {
                deleteHost(host.id);
            });

            actions.append(checkButton, toggleButton, deleteButton);
            actionTd.appendChild(actions);
            tr.appendChild(actionTd);
        }

        table.appendChild(tr);
    });
}

async function addHost() {
    if (!isAdmin()) return;

    const name = document.getElementById("telnetName").value.trim();
    const hostAddress = document.getElementById("hostAddress").value.trim();
    const port = Number(document.getElementById("telnetPort").value);

    if (!name || !hostAddress || !port) {
        showMessage("Заполни все поля.", true);
        return;
    }

    if (!Number.isInteger(port) || port < 1 || port > 65535) {
        showMessage("Порт должен быть от 1 до 65535.", true);
        return;
    }

    try {
        const result = await apiRequest("", {
            method: "POST",
            body: JSON.stringify({ name, hostAddress, port })
        });

        document.getElementById("telnetName").value = "";
        document.getElementById("hostAddress").value = "";
        document.getElementById("telnetPort").value = "";

        showMessage(result.message || "Сервер успешно добавлен.");
        await loadHosts();
    } catch (error) {
        showMessage(error.message, true);
        console.error("Ошибка добавления:", error);
    }
}

async function checkHost(id) {
    if (!isAdmin()) return;

    try {
        showMessage("Выполняется TCP-проверка...");

        const result = await apiRequest(`/check/${id}`, {
            method: "POST"
        });

        await loadHosts();
        showMessage(result.message || "Проверка завершена.");
    } catch (error) {
        showMessage(error.message, true);
        console.error("Ошибка проверки:", error);
    }
}

let isCheckingAll = false;

async function checkAll() {

    const button = document.getElementById("checkAllButton");

    isCheckingAll = true;

    if (button) {
        button.disabled = true;
        button.textContent = "Проверяем...";
    }

    showMessage("Проверяем включённые Telnet-серверы...");

    try {
        const result = await apiRequest("/check-all", {
            method: "POST"
        });

        await loadHosts();
        showMessage(result.message || "Проверка серверов завершена.");
    } catch (error) {
        showMessage(error.message, true);
        console.error("Ошибка проверки всех серверов:", error);
    } finally {
        isCheckingAll = false;

        if (button) {
            button.disabled = false;
            button.textContent = "Проверить все";
        }
    }
}

async function toggleHost(id, currentState) {
    if (!isAdmin()) return;

    try {
        const newState = !currentState;

        const result = await apiRequest(`/${id}/enabled`, {
            method: "PATCH",
            body: JSON.stringify(newState)
        });

        showMessage(result.message || "Настройки обновлены.");
        await loadHosts();
    } catch (error) {
        showMessage(error.message, true);
        console.error("Ошибка изменения обновления:", error);
    }
}

async function deleteHost(id) {
    if (!isAdmin()) return;
    if (!confirm("Удалить этот Telnet-сервер?")) return;

    try {
        const result = await apiRequest(`/${id}`, {
            method: "DELETE"
        });

        showMessage(result.message || "Сервер удалён.");
        await loadHosts();
    } catch (error) {
        showMessage(error.message, true);
        console.error("Ошибка удаления:", error);
    }
}

document.addEventListener("DOMContentLoaded", () => {
    if (isAdmin()) {
        document.getElementById("addButton")
            ?.addEventListener("click", addHost);
    }

    // Проверить все могут Admin и User
    document.getElementById("checkAllButton")
        ?.addEventListener("click", checkAll);

    loadHosts();
    setInterval(loadHosts, 30000);
}); 
