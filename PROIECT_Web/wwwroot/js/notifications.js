const notificationConnection = new signalR.HubConnectionBuilder()
    .withUrl("/chatHub")
    .withAutomaticReconnect()
    .build();

notificationConnection.start()
    .then(() => updateUnreadBadge())
    .catch(err => console.error(err));

notificationConnection.on("NewNotification", function (message) {
    updateUnreadBadge();
    showToast(message.text);
});

async function updateUnreadBadge() {
    try {
        const response = await fetch("/api/chat/unread-count");

        if (!response.ok) {
            return;
        }

        const count = await response.json();
        const badge = document.getElementById("globalUnreadBadge");

        if (!badge) {
            return;
        }

        if (count > 0) {
            badge.style.display = "flex";
            badge.innerText = count;
        } else {
            badge.style.display = "none";
            badge.innerText = "";
        }
    } catch (e) {
        console.error(e);
    }
}

function showToast(text) {
    const toast = document.createElement("div");

    toast.className = "chat-toast";
    toast.innerText = "Mesaj nou: " + text;

    document.body.appendChild(toast);

    setTimeout(() => {
        toast.classList.add("show");
    }, 100);

    setTimeout(() => {
        toast.classList.remove("show");

        setTimeout(() => {
            toast.remove();
        }, 300);
    }, 3000);
}

document.addEventListener("DOMContentLoaded", function () {
    updateUnreadBadge();
});