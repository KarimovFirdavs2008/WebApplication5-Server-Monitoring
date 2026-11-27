
const API = "/api";

let isRegister = false;

const authForm = document.getElementById("authForm");
const switchButton = document.getElementById("switchButton");
const message = document.getElementById("message");

// Показать сообщение
function showMessage(text, success = false) {
    message.textContent = text;
    message.style.color = success ? "green" : "red";
}

// Переключение между входом и регистрацией
switchButton.addEventListener("click", () => {
    isRegister = !isRegister;

    document.getElementById("formTitle").textContent =
        isRegister ? "Регистрация" : "Вход в систему";

    document.getElementById("formDescription").textContent =
        isRegister
            ? "Создайте новую учётную запись"
            : "Введите данные своей учётной записи";

    document.getElementById("submitButton").textContent =
        isRegister ? "Зарегистрироваться" : "Войти";

    document.getElementById("switchDescription").textContent =
        isRegister ? "Уже есть аккаунт?" : "Нет аккаунта?";

    switchButton.textContent =
        isRegister ? "Войти" : "Зарегистрироваться";

    showMessage("");
});

// Регистрация и вход
authForm.addEventListener("submit", async (event) => {
    event.preventDefault();

    const username =
        document.getElementById("username").value.trim();

    const password =
        document.getElementById("password").value;

    if (!username || !password) {
        showMessage("Заполните все поля.");
        return;
    }

    const endpoint = isRegister
        ? "/Auth/register"
        : "/Auth/login";

    const submitButton = document.getElementById("submitButton");
    submitButton.disabled = true;

    try {
        const response = await fetch(API + endpoint, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                username,
                password
            })
        });

        const data = await response.json().catch(() => ({}));

        if (!response.ok) {
            const errorText =
                data.title ||
                data.message ||
                Object.values(data.errors || {}).flat().join(" ") ||
                "Ошибка. Проверьте введённые данные.";

            showMessage(errorText);
            return;
        }

        // После регистрации переходим ко входу
        if (isRegister) {
            showMessage(
                "Регистрация успешна! Теперь войдите.",
                true
            );

            isRegister = false;

            document.getElementById("formTitle").textContent =
                "Вход в систему";

            document.getElementById("formDescription").textContent =
                "Введите данные своей учётной записи";

            document.getElementById("submitButton").textContent =
                "Войти";

            document.getElementById("switchDescription").textContent =
                "Нет аккаунта?";

            switchButton.textContent = "Зарегистрироваться";

            document.getElementById("password").value = "";

            return;
        }

        // Проверка JWT
        if (!data.token) {
            showMessage("Сервер не вернул JWT-токен.");
            return;
        }

        // Сохраняем авторизацию
        localStorage.setItem("token", data.token);
        localStorage.setItem("username", data.username);
        localStorage.setItem("role", data.role);

        // Открываем отдельную страницу
        window.location.href = "/dashboard.html";

    } catch (error) {
        console.error(error);
        showMessage(
            "Не удалось подключиться к серверу. Проверьте API."
        );
    } finally {
        submitButton.disabled = false;
    }
});

// Если пользователь уже вошёл — открыть кабинет
if (localStorage.getItem("token")) {
    window.location.replace("/dashboard.html");
}
