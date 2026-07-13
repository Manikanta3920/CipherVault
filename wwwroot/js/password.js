// Show / Hide Password
function togglePassword()
{

    const passwordBox = document.getElementById("passwordBox");

    if (passwordBox.type === "password")
    {
        passwordBox.type = "text";
    }
    else
    {
        passwordBox.type = "password";
    }
}

// Generate Strong Password
function generatePassword() {

    const characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*()_+-=";

    let password = "";

    for (let i = 0; i < 12; i++) {

        password += characters.charAt(
            Math.floor(Math.random() * characters.length)
        );
    }

    const passwordBox = document.getElementById("passwordBox");

    passwordBox.value = password;

    checkStrength();
}
// Copy Password
function copyPassword() {

    const passwordBox = document.getElementById("passwordBox");
    const copyButton = document.getElementById("copyButton");

    navigator.clipboard.writeText(passwordBox.value);

    copyButton.innerHTML =
        '<i class="bi bi-check-lg"></i> Copied';

    copyButton.classList.remove("btn-outline-success");
    copyButton.classList.add("btn-success");

    setTimeout(function () {

        copyButton.innerHTML =
            '<i class="bi bi-clipboard"></i>';

        copyButton.classList.remove("btn-success");
        copyButton.classList.add("btn-outline-success");

    }, 2000);

}

// Password Strength
function checkStrength() {

    const password = document.getElementById("passwordBox").value;

    const bar = document.getElementById("strengthBar");
    const text = document.getElementById("strengthText");

    // Reset for empty password
    if (password.length === 0) {

        bar.style.width = "0%";
        bar.className = "progress-bar";

        text.innerHTML = "Password Strength";

        return;
    }

    let score = 0;

    if (password.length >= 8) score++;
    if (/[A-Z]/.test(password)) score++;
    if (/[a-z]/.test(password)) score++;
    if (/[0-9]/.test(password)) score++;
    if (/[^A-Za-z0-9]/.test(password)) score++;

    if (score <= 2 && score >0) {
        bar.style.width = "25%";
        bar.className = "progress-bar bg-danger";
        text.innerHTML = "🔴 Weak";
    }
    else if (score == 3) {
        bar.style.width = "50%";
        bar.className = "progress-bar bg-warning";
        text.innerHTML = "🟡 Medium";
    }
    else if (score == 4) {
        bar.style.width = "75%";
        bar.className = "progress-bar bg-info";
        text.innerHTML = "🔵 Good";
    }
    else {
        bar.style.width = "100%";
        bar.className = "progress-bar bg-success";
        text.innerHTML = "🟢 Strong";
    }
}
// Live Password Strength
document.addEventListener("DOMContentLoaded", function() {

    const passwordBox = document.getElementById("passwordBox");

    if (passwordBox)
    {

        passwordBox.addEventListener("keyup", checkStrength);

    }

});