
document.addEventListener("DOMContentLoaded", () => {
    const role = localStorage.getItem("role");

    if (role !== "Admin") {
        document.querySelectorAll(".admin-only").forEach(element => {
            element.style.display = "none";
        });

        document.querySelectorAll(".admin-only-column").forEach(element => {
            element.style.display = "none";
        });
    }
});
