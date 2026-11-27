
const API = "/api";

// ------------------------------
// СОСТОЯНИЕ
// ------------------------------

let editingUserId = null;
let selectedUserId = null;

const token = localStorage.getItem("token");
const role = localStorage.getItem("role");

const usersTableBody =
    document.getElementById("usersTableBody");

const userForm =
    document.getElementById("userForm");

// ------------------------------
// ПРОВЕРКА АВТОРИЗАЦИИ
// ------------------------------

if (!token) {
    window.location.replace("/");
}

document.getElementById("currentUsername").textContent =
    localStorage.getItem("username") || "";

document.getElementById("currentRole").textContent =
    role || "";

if (role === "Admin") {
    document.getElementById("usersPanel")
        .classList.remove("hidden");

    loadUsers();
} else {
    document.getElementById("accessMessage").textContent =
        "Вы вошли в личный кабинет. Управление пользователями доступно только Admin.";
}

// ------------------------------
// СООБЩЕНИЯ
// ------------------------------

function showUserMessage(text, success = false) {
    const element =
        document.getElementById("userMessage");

    element.textContent = text;
    element.style.color = success ? "green" : "red";
}

// ------------------------------
// ОБЩИЙ ЗАПРОС К API
// ------------------------------

async function userApiRequest(url, options = {}) {
    const currentToken = localStorage.getItem("token");

    if (!currentToken) {
        logout();
        throw new Error("Необходимо войти в аккаунт.");
    }

    const response = await fetch(API + url, {
        ...options,
        headers: {
            ...(options.body
                ? { "Content-Type": "application/json" }
                : {}),
            ...options.headers,
            "Authorization": `Bearer ${currentToken}`
        }
    });

    if (response.status === 401) {
        logout();
        throw new Error("Сессия истекла. Войдите снова.");
    }

    if (response.status === 403) {
        throw new Error("У вас нет прав для этого действия.");
    }

    if (response.status === 204) {
        return null;
    }

    const text = await response.text();

    let data = null;

    if (text) {
        try {
            data = JSON.parse(text);
        } catch {
            data = text;
        }
    }

    if (!response.ok) {
        const errorMessage =
            typeof data === "string"
                ? data
                : data?.message ||
                data?.title ||
                "Ошибка запроса.";

        throw new Error(errorMessage);
    }

    return data;
}

// ------------------------------
// ПОЛУЧИТЬ ВСЕХ ПОЛЬЗОВАТЕЛЕЙ
// ------------------------------

async function loadUsers() {
    if (role !== "Admin") return;

    try {
        const users = await userApiRequest("/User");

        renderUsers(Array.isArray(users) ? users : []);

        showUserMessage(
            "Список пользователей загружен.",
            true
        );

    } catch (error) {
        showUserMessage(error.message);
        console.error(error);
    }
}

// ------------------------------
// ОТОБРАЖЕНИЕ ТАБЛИЦЫ
// ------------------------------

function renderUsers(users) {
    usersTableBody.innerHTML = "";

    if (users.length === 0) {
        const row = document.createElement("tr");
        const cell = document.createElement("td");

        cell.colSpan = 5;
        cell.textContent = "Пользователи не найдены.";

        row.appendChild(cell);
        usersTableBody.appendChild(row);

        return;
    }

    users.forEach(user => {
        const id = user.id ?? user.Id;
        const username = user.username ?? user.Username;
        const userRole = user.role ?? user.Role;
        const isActive = user.isActive ?? user.IsActive;

        const statusCell = document.createElement("td");

        statusCell.textContent = isActive
            ? "Активен"
            : "Отключён";

        statusCell.style.color = isActive
            ? "green"
            : "red";

        const row = document.createElement("tr");
        row.dataset.id = id;

        if (Number(id) === Number(selectedUserId)) {
            row.classList.add("selected-row");
        }

        const idCell = document.createElement("td");
        idCell.textContent = id;

        const usernameCell = document.createElement("td");
        usernameCell.textContent = username ?? "";

        const roleCell = document.createElement("td");
        roleCell.textContent = userRole ?? "";

        const actionsCell = document.createElement("td");

        const editButton = document.createElement("button");
        editButton.type = "button";
        editButton.className = "edit-user-button";
        editButton.textContent = "Изменить";
        editButton.dataset.action = "edit";
        editButton.dataset.id = id;

        const deleteButton = document.createElement("button");
        deleteButton.type = "button";
        deleteButton.className = "delete-user-button";
        deleteButton.textContent = "Удалить";
        deleteButton.dataset.action = "delete";
        deleteButton.dataset.id = id;

        const statusButton = document.createElement("button");

        statusButton.type = "button";
        statusButton.textContent = isActive
            ? "Отключить"
            : "Активировать";

        statusButton.dataset.action = "status";
        statusButton.dataset.id = id;
        statusButton.dataset.active = String(isActive);

        const roleButton = document.createElement("button");

        roleButton.type = "button";
        roleButton.className = "role-user-button";

        roleButton.textContent = userRole === "Admin"
            ? "Сделать User"
            : "Сделать Admin";

        roleButton.dataset.action = "role";
        roleButton.dataset.id = id;
        roleButton.dataset.role = userRole;
        
        actionsCell.append(
            editButton,
            deleteButton,
            statusButton,
            roleButton
        );
        
        row.append(
            idCell,
            usernameCell,
            roleCell,
            statusCell,
            actionsCell
        );

        usersTableBody.appendChild(row);
    });
}

// ------------------------------
// ВЫБОР ПОЛЬЗОВАТЕЛЯ
// ------------------------------

function selectUser(id, username, userRole) {
    selectedUserId = id;

    document.getElementById("selectedUserInfo").textContent =
        `Выбран пользователь: ID ${id}, имя: ${username}, роль: ${userRole}`;

    document.querySelectorAll(".users-table tbody tr")
        .forEach(row => {
            row.classList.toggle(
                "selected-row",
                Number(row.dataset.id) === Number(id)
            );
        });
}

document.addEventListener("DOMContentLoaded", () => {

    if (!usersTableBody) {
        console.error("Таблица пользователей не найдена.");
        return;
    }

    usersTableBody.addEventListener("click", async (event) => {

        const button = event.target.closest("button[data-action]");

        if (button) {
            const id = Number(button.dataset.id);

            if (button.dataset.action === "edit") {
                await editUser(id);
            }

            if (button.dataset.action === "delete") {
                await deleteUser(id);
            }

            if (button.dataset.action === "status") {
                const isActive = button.dataset.active === "true";
                await updateUserStatus(id, !isActive);
            }

            if (button.dataset.action === "role") {
                const currentRole = button.dataset.role;

                const newRole = currentRole === "Admin"
                    ? "User"
                    : "Admin";

                await updateUserRole(id, newRole);
            }

            return;
        }

        const row = event.target.closest("tr[data-id]");

        if (!row) return;

        const cells = row.children;

        selectUser(
            Number(row.dataset.id),
            cells[1].textContent,
            cells[2].textContent
        );
    });
});

// ------------------------------
// ПОИСК ПО ID
// ------------------------------

document.getElementById("searchUserButton").addEventListener("click", async () => {
    const searchValue = document
        .getElementById("searchUserId")
        .value.trim()
        .toLowerCase();

    if (!searchValue) {
        await loadUsers();
        return;
    }

    try {
        const users = await userApiRequest("/User");

        const filteredUsers = users.filter(user => {
            const id = String(user.id ?? user.Id);
            const username = String(user.username ?? user.Username ?? "")
                .toLowerCase();

            return id === searchValue || username.includes(searchValue);
        });

        renderUsers(filteredUsers);

        if (filteredUsers.length === 0) {
            showUserMessage("Пользователи не найдены.", true);
        } else {
            showUserMessage(`Найдено пользователей: ${filteredUsers.length}`);
        }
    } catch (error) {
        console.error("Ошибка поиска:", error);
        showUserMessage("Ошибка поиска пользователей.", true);
    }
});

// ------------------------------
// ПОКАЗАТЬ ВСЕХ
// ------------------------------

document.getElementById("showAllUsersButton")
    .addEventListener("click", () => {

        selectedUserId = null;

        document.getElementById("searchUserId").value = "";

        document.getElementById("selectedUserInfo").textContent =
            "Пользователь не выбран.";

        loadUsers();
    });

// ------------------------------
// СОЗДАНИЕ И ИЗМЕНЕНИЕ
// ------------------------------

userForm.addEventListener("submit", async (event) => {
    event.preventDefault();

    const username =
        document.getElementById("newUsername").value.trim();

    const password =
        document.getElementById("newPassword").value;

    if (!username) {
        showUserMessage("Введите имя пользователя.");
        return;
    }

    try {
        if (editingUserId === null) {

            // СОЗДАНИЕ
            if (password.length < 2) {
                showUserMessage(
                    "Пароль должен содержать минимум  символов."
                );
                return;
            }

            await userApiRequest("/User", {
                method: "POST",
                body: JSON.stringify({
                    username,
                    password
                })
            });

            showUserMessage(
                "Пользователь успешно создан.",
                true
            );

        } else {

            // ИЗМЕНЕНИЕ
            if (password.length > 0 && password.length < 2) {
                showUserMessage(
                    "Новый пароль должен содержать минимум  символов."
                );
                return;
            }

            await userApiRequest(`/User/${editingUserId}`, {
                method: "PUT",
                body: JSON.stringify({
                    username,
                    password: password || null
                })
            });

            showUserMessage(
                "Пользователь успешно изменён.",
                true
            );
        }

        resetUserForm();
        await loadUsers();

    } catch (error) {
        showUserMessage(error.message);
        console.error(error);
    }
});

// ------------------------------
// ПОЛУЧИТЬ ПОЛЬЗОВАТЕЛЯ ДЛЯ ИЗМЕНЕНИЯ
// ------------------------------

async function editUser(id) {
    try {
        const user = await userApiRequest(`/User/${id}`);

        const userId = user.id ?? user.Id;
        const username = user.username ?? user.Username;

        editingUserId = userId;
        selectedUserId = userId;

        document.getElementById("newUsername").value =
            username ?? "";

        document.getElementById("newPassword").value = "";

        document.getElementById("userFormTitle").textContent =
            `Изменить пользователя ID ${userId}`;

        document.getElementById("saveUserButton").textContent =
            "Сохранить изменения";

        document.getElementById("cancelEditButton")
            .classList.remove("hidden");

        document.getElementById("selectedUserInfo").textContent =
            `Редактируется пользователь ID ${userId}`;

        showUserMessage(
            "Измени имя. Чтобы сохранить старый пароль, оставь поле пустым.",
            true
        );

        renderCurrentSelection();

        document.getElementById("usersPanel")
            .scrollIntoView({ behavior: "smooth" });

    } catch (error) {
        showUserMessage(error.message);
    }
}

function renderCurrentSelection() {
    document.querySelectorAll(".users-table tbody tr")
        .forEach(row => {
            row.classList.toggle(
                "selected-row",
                Number(row.dataset.id) === Number(selectedUserId)
            );
        });
}


async function updateUserStatus(id, isActive) {
    const action = isActive ? "активировать" : "отключить";

    const confirmed = confirm(
        `Вы действительно хотите ${action} пользователя ID ${id}?`
    );

    if (!confirmed) return;

    try {
        await userApiRequest(`/User/${id}/status`, {
            method: "PATCH",
            body: JSON.stringify({
                isActive: isActive
            })
        });

        showUserMessage(
            isActive
                ? "Пользователь активирован."
                : "Пользователь отключён.",
            true
        );

        await loadUsers();

    } catch (error) {
        showUserMessage(error.message);
        console.error(error);
    }
}


// ------------------------------
// УДАЛЕНИЕ
// ------------------------------

async function deleteUser(id) {
    const confirmed = confirm(
        `Вы действительно хотите удалить пользователя ID ${id}?`
    );

    if (!confirmed) return;

    try {
        await userApiRequest(`/User/${id}`, {
            method: "DELETE"
        });

        showUserMessage(
            `Пользователь ID ${id} удалён.`,
            true
        );

        if (Number(selectedUserId) === id) {
            selectedUserId = null;

            document.getElementById("selectedUserInfo").textContent =
                "Пользователь не выбран.";
        }

        if (Number(editingUserId) === id) {
            resetUserForm();
        }

        await loadUsers();

    } catch (error) {
        showUserMessage(error.message);
    }
}


async function updateUserRole(id, newRole) {
    const confirmed = confirm(
        `Изменить роль пользователя ID ${id} на ${newRole}?`
    );

    if (!confirmed) return;

    try {
        const result = await userApiRequest(`/User/${id}/role`, {
            method: "PATCH",
            body: JSON.stringify({
                role: newRole
            })
        });

        showUserMessage(
            result.message || "Роль пользователя изменена.",
            true
        );

        await loadUsers();

    } catch (error) {
        showUserMessage(error.message);
        console.error("Ошибка изменения роли:", error);
    }
}


// ------------------------------
// СБРОС ФОРМЫ
// ------------------------------

function resetUserForm() {
    editingUserId = null;
    userForm.reset();

    document.getElementById("userFormTitle").textContent =
        "Создать пользователя";

    document.getElementById("saveUserButton").textContent =
        "Создать пользователя";

    document.getElementById("cancelEditButton")
        .classList.add("hidden");
}

document.getElementById("cancelEditButton")
    .addEventListener("click", () => {

        resetUserForm();
        showUserMessage("");
    });



