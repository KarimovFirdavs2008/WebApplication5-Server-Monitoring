
const token = localStorage.getItem("token");
const role = localStorage.getItem("role");

if (!token) {
    window.location.replace("/");
}

document.getElementById("currentUsername").textContent =
    localStorage.getItem("username") || "";

document.getElementById("currentRole").textContent = role || "";

async function getData(url) {
    const response = await fetch(url, {
        method: "GET",
        headers: {
            "Authorization": `Bearer ${token}`
        }
    });

    if (!response.ok) {
        throw new Error(`Ошибка ${response.status}: ${url}`);
    }

    return await response.json();
}

function updatePingStats(hosts) {
    const total = hosts.length;
    const active = hosts.filter(x =>
        x.isActive === true || x.IsActive === true
    ).length;

    document.getElementById("pingTotal").textContent = total;
    document.getElementById("pingActive").textContent = active;
    document.getElementById("pingInactive").textContent = total - active;
}

function updateTelnetStats(hosts) {
    const total = hosts.length;
    const active = hosts.filter(x =>
        x.isActive === true || x.IsActive === true
    ).length;

    document.getElementById("telnetTotal").textContent = total;
    document.getElementById("telnetActive").textContent = active;
    document.getElementById("telnetInactive").textContent = total - active;
}

function updateUsersStats(users) {
    const total = users.length;

    const active = users.filter(x =>
        (x.isActive ?? x.IsActive) === true
    ).length;

    document.getElementById("usersTotal").textContent = total;
    document.getElementById("usersActive").textContent = active;
    document.getElementById("usersInactive").textContent = total - active;
}


async function loadDashboardStats() {
    const message = document.getElementById("statsMessage");

    try {
        // Общая статистика доступна Admin и User
        const [pingHosts, telnetHosts] = await Promise.all([
            getData("/api/Ping"),
            getData("/api/Telnet")
        ]);

        updatePingStats(pingHosts);
        updateTelnetStats(telnetHosts);

        // Статистика пользователей только для Admin
        if (role === "Admin") {
            const users = await getData("/api/User");
            updateUsersStats(users);
        }

        message.textContent =
            "Последнее обновление: " + new Date().toLocaleTimeString();

    } catch (error) {
        console.error("Ошибка загрузки статистики:", error);

        message.textContent =
            "Не удалось загрузить статистику. Проверь API и авторизацию.";
    }
}


loadDashboardStats();

// Обновлять статистику каждые 30 секунд
setInterval(loadDashboardStats, 30000);
