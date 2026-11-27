function logout() {
    localStorage.removeItem("token");
    localStorage.removeItem("username");
    localStorage.removeItem("role");

    window.location.replace("/");
}

document.getElementById("logoutButton")
    ?.addEventListener("click", logout);