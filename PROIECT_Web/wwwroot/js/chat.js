const conversationId = document.getElementById("conversationId")?.value;
const senderId = document.getElementById("senderId")?.value;
const receiverId = document.getElementById("receiverId")?.value;

const messagesList = document.getElementById("messagesList");
const messageInput = document.getElementById("messageInput");
const sendButton = document.getElementById("sendButton");

if (conversationId && conversationId !== "0") {
    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/chatHub")
        .withAutomaticReconnect()
        .build();

    connection.start()
        .then(() => {
            connection.invoke("JoinConversation", parseInt(conversationId));
        })
        .catch(err => console.error(err));

    connection.on("ReceiveMessage", function (message) {

        const bubble =
            document.createElement("div");

        bubble.classList.add("message-bubble");

        bubble.setAttribute(
            "data-message-id",
            message.id
        );

        if (message.senderId === senderId) {
            bubble.classList.add("my-message");
        } else {
            bubble.classList.add("other-message");
        }

        bubble.innerHTML = `
        <div class="message-text">
            ${escapeHtml(message.text)}
        </div>

        <small>
            ${message.sentAt}
        </small>
    `;

        messagesList.appendChild(bubble);

        messagesList.scrollTop =
            messagesList.scrollHeight;
    });
    connection.on("UserTyping", function (username) {

        const typingElement =
            document.getElementById("typingIndicator");

        if (!typingElement)
            return;

        typingElement.innerText =
            `${username} is typing...`;

        clearTimeout(window.typingTimeout);

        window.typingTimeout = setTimeout(() => {
            typingElement.innerText = "";
        }, 1500);
    });

    sendButton.addEventListener("click", sendMessage);

    messageInput.addEventListener("keydown", function (event) {
        if (event.key === "Enter") {
            sendMessage();
        }
    });
    messageInput.addEventListener("input", function () {

        connection.invoke(
            "Typing",
            parseInt(conversationId),
            senderId
        );
    });

    function sendMessage() {

        const text = messageInput.value.trim();

        if (!text)
            return;

        const replyToMessageId =
            document.getElementById("replyToMessageId")?.value;

        connection.invoke(
            "SendMessage",
            parseInt(conversationId),
            senderId,
            receiverId,
            text,
            replyToMessageId
                ? parseInt(replyToMessageId)
                : null
        )
            .then(() => {

                messageInput.value = "";

                cancelReply();

            })
            .catch(err => console.error(err));
    }

    function escapeHtml(text) {
        const div = document.createElement("div");
        div.textContent = text;
        return div.innerHTML;
    }

    window.editMessage = function (messageId) {
        const newText = prompt("Edit message:");

        if (!newText)
            return;

        connection.invoke(
            "EditMessage",
            messageId,
            newText
        );
    };

    window.deleteMessage = function (messageId) {

        if (!confirm("Delete message?"))
            return;

        connection.invoke(
            "DeleteMessage",
            messageId
        );
    };

    window.replyToMessage = function (
        messageId,
        text
    ) {
        document
            .getElementById("replyToMessageId")
            .value = messageId;

        document
            .getElementById("replyPreviewText")
            .innerText = text;

        document
            .getElementById("replyPreview")
            .style.display = "flex";
    };

    window.cancelReply = function () {

        document
            .getElementById("replyToMessageId")
            .value = "";

        document
            .getElementById("replyPreview")
            .style.display = "none";
    };

    messagesList.scrollTop = messagesList.scrollHeight;

    connection.on("UserOnline", function (userId) {

        if (userId !== receiverId)
            return;

        const status =
            document.querySelector(".offline-status");

        if (status) {
            status.className = "online-status";
            status.innerText = "● Online";
        }
    });

    connection.on("UserOffline", function (userId) {

        if (userId !== receiverId)
            return;

        const status =
            document.querySelector(".online-status");

        if (status) {
            status.className = "offline-status";
            status.innerText = "Offline";
        }
    });

    connection.on("MessageEdited", function (message) {
            const bubble =
                document.querySelector(
                    `[data-message-id='${message.messageId}']`
                );

            if (!bubble)
                return;

            bubble.querySelector(".message-text")
                .innerHTML =
                `${message.text}
             <small>(edited)</small>`;
    });
    connection.on("MessageDeleted", function (messageId) {
            const bubble =
                document.querySelector(
                    `[data-message-id='${messageId}']`
                );

            if (!bubble)
                return;

            bubble.querySelector(".message-text")
                .innerHTML =
                "<i>This message was deleted</i>";
    });
}