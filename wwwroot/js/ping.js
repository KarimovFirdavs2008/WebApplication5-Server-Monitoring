
const API = "/api/Ping";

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

    if (!response.ok) {
        throw new Error(data.message || `Ошибка сервера: ${response.status}`);
    }

    return data;
}

function showMessage(message) {
    document.getElementById("message").textContent = message;
}

function formatLastChecked(date) {
    if (!date) return "Ещё не проверялся";

    const checkedDate = new Date(date);

    if (isNaN(checkedDate.getTime())) return "Нет данных";

    return checkedDate.toLocaleString("ru-RU");
}

async function loadHosts() {
    try {
        const hosts = await apiRequest("");
        renderHosts(hosts);
    } catch (error) {
        showMessage(error.message);
        console.error(error);
    }
}

function renderHosts(hosts) {
    const table = document.getElementById("pingTable");
    table.replaceChildren();

    if (!hosts.length) {
        const tr = document.createElement("tr");
        const td = document.createElement("td");

        td.colSpan = isAdmin() ? 7 : 6;
        td.textContent = "Хосты пока не добавлены.";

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
        addressTd.textContent = host.hostAddress;

        const statusTd = document.createElement("td");
        statusTd.textContent = host.isActive
            ? "Активен"
            : host.lastStatus === "Ожидание"
                ? "Ожидание"
                : "Неактивен";

        statusTd.className = host.isActive
            ? "active"
            : host.lastStatus === "Ожидание"
                ? "waiting"
                : "inactive";

        const enabledTd = document.createElement("td");
        enabledTd.textContent = host.isEnabled ? "Да" : "Нет";
        enabledTd.style.color = host.isEnabled ? "#16a34a" : "#dc2626";
        enabledTd.style.fontWeight = "bold";

        const checkedTd = document.createElement("td");
        checkedTd.textContent = formatLastChecked(host.lastCheckedAt);

        tr.append(
            idTd,
            nameTd,
            addressTd,
            statusTd,
            enabledTd,
            checkedTd
        );

        if (isAdmin()) {
            const actionTd = document.createElement("td");
            const actions = document.createElement("div");
            actions.className = "actions";

            const checkButton = document.createElement("button");
            checkButton.textContent = "Проверить";
            checkButton.disabled = !host.isEnabled;

            if (host.isEnabled) {
                checkButton.addEventListener("click", () => checkHost(host.id));
            }

            const toggleButton = document.createElement("button");
            toggleButton.textContent = host.isEnabled ? "Отключить" : "Включить";
            toggleButton.style.background = host.isEnabled ? "#e67e22" : "#16a34a";

            toggleButton.addEventListener("click", () => {
                toggleHost(host.id, !host.isEnabled);
            });

            const deleteButton = document.createElement("button");
            deleteButton.textContent = "Удалить";
            deleteButton.style.background = "#c0392b";

            deleteButton.addEventListener("click", () => deleteHost(host.id));

            actions.append(checkButton, toggleButton, deleteButton);
            actionTd.appendChild(actions);
            tr.appendChild(actionTd);
        }

        table.appendChild(tr);
    });
}

async function addHost() {
    if (!isAdmin()) return;

    const name = document.getElementById("pingName").value.trim();
    const hostAddress = document.getElementById("hostAddress").value.trim();

    if (!name || !hostAddress) {
        showMessage("Заполни имя пинга и адрес хоста.");
        return;
    }

    try {
        const result = await apiRequest("", {
            method: "POST",
            body: JSON.stringify({ name, hostAddress })
        });

        document.getElementById("pingName").value = "";
        document.getElementById("hostAddress").value = "";

        showMessage(result.message || "Хост добавлен.");
        await loadHosts();
    } catch (error) {
        showMessage(error.message);
    }
}

async function checkHost(id) {
    if (!isAdmin()) return;

    try {
        showMessage("Выполняется проверка...");

        const result = await apiRequest(`/check/${id}`, {
            method: "POST"
        });

        showMessage(result.message || "Проверка завершена.");
        await loadHosts();
    } catch (error) {
        showMessage(error.message);
    }
}

async function toggleHost(id, isEnabled) {
    if (!isAdmin()) return;

    try {
        const result = await apiRequest(`/${id}/enabled`, {
            method: "PATCH",
            body: JSON.stringify(isEnabled)
        });

        showMessage(result.message || "Настройки обновлены.");
        await loadHosts();
    } catch (error) {
        showMessage(error.message);
    }
}

async function checkAll() {

    const button = document.getElementById("checkAllButton");
    button.disabled = true;

    showMessage("Проверяем включённые хосты...");

    try {
        const result = await apiRequest("/check-all", {
            method: "POST"
        });

        showMessage(result.message || "Проверка завершена.");
        await loadHosts();
    } catch (error) {
        showMessage(error.message);
    } finally {
        button.disabled = false;
    }
}

async function deleteHost(id) {
    if (!isAdmin()) return;
    if (!confirm("Удалить этот хост?")) return;

    try {
        const result = await apiRequest(`/${id}`, {
            method: "DELETE"
        });

        showMessage(result.message || "Хост удалён.");
        await loadHosts();
    } catch (error) {
        showMessage(error.message);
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
